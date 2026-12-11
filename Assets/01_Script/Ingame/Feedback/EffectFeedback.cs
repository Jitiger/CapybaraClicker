using UnityEngine;

// 손으로 때리면 누른 자리에 이펙트를 풀에서 꺼내 재생하는 피드백.
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private ParticleSystem _effectPrefab;

    [Header("풀")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 30;

    private PrefabPool<PooledEffect> _pool;

    private void Awake()
    {
        // 이펙트는 재생이 끝나야 풀로 돌아가므로 PooledEffect를 붙여 꺼낸다.
        _pool = new PrefabPool<PooledEffect>(_effectPrefab.name, CreateEffect, _defaultCapacity, _maxSize);
    }

    private void OnDestroy()
    {
        // 풀과 풀 부모를 함께 치운다.
        _pool.Dispose();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 오리의 자동 공격에는 이펙트를 띄우지 않는다.
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 풀에서 꺼내 누른 자리에 재생하고, 끝나면 풀로 돌려받는다.
        PooledEffect effect = _pool.Get();
        effect.Play(clickInfo.HitPosition, _pool.Release);
    }

    private PooledEffect CreateEffect(Transform root)
    {
        // 풀 부모 아래에 새 이펙트를 만들고, 풀 반납용 컴포넌트가 없으면 붙인다.
        ParticleSystem instance = Instantiate(_effectPrefab, root);
        if (!instance.TryGetComponent(out PooledEffect effect))
        {
            effect = instance.gameObject.AddComponent<PooledEffect>();
        }

        return effect;
    }
}
