using UnityEngine;
using UnityEngine.Pool;

// 손으로 때리면 누른 자리에 이펙트를 풀에서 꺼내 재생하는 피드백.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private ParticleSystem _effectPrefab;

    [Header("풀")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 30;

    private ObjectPool<PooledEffect> _pool;
    private Transform _poolRoot;

    private void Awake()
    {
        // 프리팹이 없으면 풀을 만들지 않는다.
        if (_effectPrefab == null)
        {
            return;
        }

        // 꺼낸 이펙트를 모아 둘 부모를 씬 루트에 만든다.
        _poolRoot = new GameObject($"[Pool] {_effectPrefab.name}").transform;

        // 꺼낼 때 켜고, 돌려받을 때 끄는 풀을 만든다.
        _pool = new ObjectPool<PooledEffect>(
            CreateEffect,
            effect => effect.gameObject.SetActive(true),
            effect => effect.gameObject.SetActive(false),
            DestroyEffect,
            true,
            _defaultCapacity,
            _maxSize);
    }

    private void OnDestroy()
    {
        // 풀 부모를 함께 지운다.
        if (_poolRoot != null)
        {
            Destroy(_poolRoot.gameObject);
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 오리의 자동 공격에는 이펙트를 띄우지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 프리팹이 비어 있으면 알리고 끝낸다.
        if (_pool == null)
        {
            Debug.LogError($"{nameof(EffectFeedback)}: 이펙트 프리팹이 비어 있습니다.", this);
            return;
        }

        // 풀에서 꺼내 누른 자리에 재생하고, 끝나면 풀로 돌려받는다.
        PooledEffect effect = _pool.Get();
        effect.Play(clickInfo.HitPosition, _pool.Release);
    }

    private PooledEffect CreateEffect()
    {
        // 풀 부모 아래에 새 이펙트를 만들고, 풀 반납용 컴포넌트를 붙인다.
        ParticleSystem instance = Instantiate(_effectPrefab, _poolRoot);
        if (!instance.TryGetComponent(out PooledEffect effect))
        {
            effect = instance.gameObject.AddComponent<PooledEffect>();
        }

        return effect;
    }

    private void DestroyEffect(PooledEffect effect)
    {
        // 풀이 가득 차 넘친 이펙트는 지운다.
        if (effect != null)
        {
            Destroy(effect.gameObject);
        }
    }
}
