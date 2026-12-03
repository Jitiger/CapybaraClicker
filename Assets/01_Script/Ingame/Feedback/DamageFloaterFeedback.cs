using UnityEngine;
using UnityEngine.Pool;

// 맞으면 대미지 플로터를 풀에서 꺼내 띄우는 피드백.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private DamageFloater _damageFloaterPrefab;
    [SerializeField] private float _offsetX = 0.3f;
    [SerializeField] private float _offsetY = 0.15f;

    [Header("풀")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 30;

    private ObjectPool<DamageFloater> _pool;
    private Transform _poolRoot;

    private void Awake()
    {
        // 프리팹이 없으면 풀을 만들지 않는다.
        if (_damageFloaterPrefab == null)
        {
            return;
        }

        // 꺼낸 플로터를 모아 둘 부모를 씬 루트에 만든다.
        _poolRoot = new GameObject($"[Pool] {_damageFloaterPrefab.name}").transform;

        // 꺼낼 때 켜고, 돌려받을 때 끄는 풀을 만든다.
        _pool = new ObjectPool<DamageFloater>(
            CreateFloater,
            floater => floater.gameObject.SetActive(true),
            floater => floater.gameObject.SetActive(false),
            DestroyFloater,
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
        // 프리팹이 비어 있으면 알리고 끝낸다.
        if (_pool == null)
        {
            Debug.LogError($"{nameof(DamageFloaterFeedback)}: DamageFloater 프리팹이 비어 있습니다.", this);
            return;
        }

        // 숫자가 겹치지 않도록 위치를 조금 흔든다.
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));

        // 풀에서 꺼내 띄우고, 끝나면 풀로 돌려받는다.
        DamageFloater floater = _pool.Get();
        floater.Show(clickInfo.WithHitPosition(clickInfo.HitPosition + offset), _pool.Release);
    }

    private DamageFloater CreateFloater()
    {
        // 풀 부모 아래에 새 플로터를 만든다.
        return Instantiate(_damageFloaterPrefab, _poolRoot);
    }

    private void DestroyFloater(DamageFloater floater)
    {
        // 풀이 가득 차 넘친 플로터는 지운다.
        if (floater != null)
        {
            Destroy(floater.gameObject);
        }
    }
}
