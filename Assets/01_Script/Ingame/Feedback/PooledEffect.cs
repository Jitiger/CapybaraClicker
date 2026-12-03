using System;
using UnityEngine;

// 파티클 이펙트가 끝나면 스스로 지워지는 대신 풀로 돌아가게 하는 클래스.
[RequireComponent(typeof(ParticleSystem))]
public class PooledEffect : MonoBehaviour
{
    private ParticleSystem _particleSystem;
    private Action<PooledEffect> _onFinished;

    private void Awake()
    {
        // 끝났을 때 Destroy 대신 OnParticleSystemStopped가 불리게 바꾼다.
        _particleSystem = GetComponent<ParticleSystem>();
        ParticleSystem.MainModule main = _particleSystem.main;
        main.stopAction = ParticleSystemStopAction.Callback;
        main.loop = false;
    }

    public void Play(Vector2 position, Action<PooledEffect> onFinished)
    {
        // 끝났을 때 부를 콜백을 기억한다.
        _onFinished = onFinished;

        // 자리를 옮기고 처음부터 다시 재생한다.
        transform.position = position;
        _particleSystem.Clear(true);
        _particleSystem.Play(true);
    }

    private void OnParticleSystemStopped()
    {
        // 재생이 끝났음을 알리고, 콜백이 없으면 스스로 끈다.
        if (_onFinished != null)
        {
            _onFinished(this);
            return;
        }

        gameObject.SetActive(false);
    }
}
