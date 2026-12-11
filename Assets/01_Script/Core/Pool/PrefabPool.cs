using System;
using UnityEngine;
using UnityEngine.Pool;

// 프리팹 하나를 미리 만들어 두고 꺼내 쓴 뒤 돌려받는 풀.
// 만들어 둔 것은 씬 루트의 전용 부모 아래에 모아 두고, 풀이 가득 차 넘친 것만 지운다.
public class PrefabPool<T> where T : Component
{
    private readonly ObjectPool<T> _pool;
    private readonly Func<Transform, T> _create;
    private Transform _root;

    public PrefabPool(T prefab, int defaultCapacity, int maxSize)
        : this(prefab != null ? prefab.name : null, root => UnityEngine.Object.Instantiate(prefab, root), defaultCapacity, maxSize)
    {
        // 프리팹이 없으면 무엇을 만들어야 할지 알 수 없다.
        if (prefab == null)
        {
            throw new ArgumentNullException(nameof(prefab));
        }
    }

    public PrefabPool(string name, Func<Transform, T> create, int defaultCapacity, int maxSize)
    {
        // 만드는 방법을 모르면 풀을 둘 수 없다.
        _create = create ?? throw new ArgumentNullException(nameof(create));

        // 꺼낸 것을 모아 둘 부모를 씬 루트에 만든다.
        _root = new GameObject($"[Pool] {name}").transform;

        // 꺼낼 때 켜고, 돌려받을 때 끄고, 넘친 것은 지우는 풀을 만든다.
        _pool = new ObjectPool<T>(CreateInstance, OnGet, OnRelease, OnDestroyed, true, defaultCapacity, maxSize);
    }

    public T Get()
    {
        // 풀에서 하나 꺼낸다. 남은 것이 없으면 새로 만든다.
        return _pool.Get();
    }

    public void Release(T instance)
    {
        // 다 쓴 것을 풀로 돌려보낸다.
        _pool.Release(instance);
    }

    public void Dispose()
    {
        // 풀을 비우고 모아 두던 부모까지 함께 지운다.
        _pool.Clear();

        if (_root != null)
        {
            UnityEngine.Object.Destroy(_root.gameObject);
            _root = null;
        }
    }

    private T CreateInstance()
    {
        // 새로 만드는 것은 풀 부모 아래에 둔다.
        return _create(_root);
    }

    private static void OnGet(T instance)
    {
        // 꺼낸 것을 켠다.
        instance.gameObject.SetActive(true);
    }

    private static void OnRelease(T instance)
    {
        // 돌려받은 것을 꺼 둔다.
        instance.gameObject.SetActive(false);
    }

    private static void OnDestroyed(T instance)
    {
        // 풀이 가득 차 넘친 것은 지운다.
        if (instance != null)
        {
            UnityEngine.Object.Destroy(instance.gameObject);
        }
    }
}
