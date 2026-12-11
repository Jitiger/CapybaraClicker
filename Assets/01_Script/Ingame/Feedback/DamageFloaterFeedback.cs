using UnityEngine;

// 맞으면 대미지 플로터를 풀에서 꺼내 띄우는 피드백.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private DamageFloater _damageFloaterPrefab;
    [SerializeField] private float _offsetX = 0.3f;
    [SerializeField] private float _offsetY = 0.15f;

    [Header("풀")]
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 30;

    private PrefabPool<DamageFloater> _pool;

    private void Awake()
    {
        // 프리팹 하나를 꺼내 쓰고 돌려받는 풀을 만든다.
        _pool = new PrefabPool<DamageFloater>(_damageFloaterPrefab, _defaultCapacity, _maxSize);
    }

    private void OnDestroy()
    {
        // 풀과 풀 부모를 함께 치운다.
        _pool.Dispose();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 숫자가 겹치지 않도록 위치를 조금 흔든다.
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));

        // 풀에서 꺼내 띄우고, 끝나면 풀로 돌려받는다.
        DamageFloater floater = _pool.Get();
        floater.Show(clickInfo.WithHitPosition(clickInfo.HitPosition + offset), _pool.Release);
    }
}
