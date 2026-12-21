using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 공지 목록을 들고, 시작할 때와 정해 둔 분마다 저장소에서 다시 읽어 오는 싱글톤 클래스.
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    // 공지를 다시 읽어 오는 간격(분)
    [SerializeField] private float _refreshIntervalMinutes = 5f;

    private INoticeRepository _repository;

    // 마지막으로 읽어 온 공지 목록
    private IReadOnlyList<Notice> _notices = Array.Empty<Notice>();

    // 공지 목록이 바뀌거나 읽기에 실패할 때마다 호출되는 이벤트. 공지 창이 다시 그린다.
    public event Action OnNoticesChanged;

    // 지금 들고 있는 공지 목록. 읽기만 할 수 있다.
    public IReadOnlyList<Notice> Notices => _notices;

    // 아직 한 번도 읽지 못했으면 false다.
    public bool HasLoaded { get; private set; }

    // 마지막 읽기에 실패했으면 true다.
    public bool HasError { get; private set; }

    protected override void OnAwake()
    {
        // 1. 공지는 Supabase의 notices 표에서 읽는다.
        _repository = new SupabaseNoticeRepository();
    }

    private void Start()
    {
        // 지금 한 번 읽고, 그 뒤로 정해 둔 분마다 다시 읽는다. 오브젝트가 사라지면 멈춘다.
        RefreshLoopAsync().Forget();
    }

    private async UniTaskVoid RefreshLoopAsync()
    {
        while (!destroyCancellationToken.IsCancellationRequested)
        {
            // 1. 공지를 읽어 온다.
            await RefreshAsync();

            // 2. 정해 둔 분만큼 기다린다. 게임 속도(timeScale)와 상관없이 실제 시간으로 센다.
            bool isCanceled = await UniTask
                .Delay(TimeSpan.FromMinutes(_refreshIntervalMinutes), DelayType.Realtime, cancellationToken: destroyCancellationToken)
                .SuppressCancellationThrow();

            // 3. 기다리는 동안 오브젝트가 사라졌으면 멈춘다.
            if (isCanceled)
            {
                return;
            }
        }
    }

    private async UniTask RefreshAsync()
    {
        try
        {
            // 1. 저장소에서 모든 공지를 읽는다.
            IReadOnlyList<Notice> notices = await _repository.LoadAllAsync(destroyCancellationToken);

            // 2. 받은 목록으로 바꾼다.
            _notices = notices;
            HasLoaded = true;
            HasError = false;
            Debug.Log($"공지 {notices.Count}개를 읽어 왔습니다.");
        }
        catch (OperationCanceledException)
        {
            // 오브젝트가 사라져 멈춘 것이므로 알리지 않는다.
            return;
        }
        catch (Exception exception)
        {
            // 읽지 못했으면 들고 있던 목록은 그대로 두고 실패만 표시한다.
            HasError = true;
            Debug.LogWarning($"공지를 읽어 오지 못했습니다: {exception.Message}");
        }

        // 3. 성공이든 실패든 화면에 알린다.
        OnNoticesChanged?.Invoke();
    }
}
