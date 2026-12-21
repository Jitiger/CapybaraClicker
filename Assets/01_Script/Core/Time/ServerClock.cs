using System;
using System.Globalization;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버가 알려 준 시각으로 지금 시각을 알려 주는 정적 클래스
public static class ServerClock
{
    // 서버가 알려 준 시각
    private static DateTime _serverTime;

    // 서버 시각을 받은 순간. 게임을 켠 뒤 흐른 시간(초)으로 적어 둔다
    private static double _receivedAt;

    // 서버 시각을 받았는지. false인 동안에는 Now와 Today를 쓰지 않는다
    public static bool IsSynced { get; private set; }

    // 지금 시각 = 받은 서버 시각 + 받은 뒤로 흐른 시간
    public static DateTime Now => _serverTime.AddSeconds(Time.realtimeSinceStartupAsDouble - _receivedAt);

    // 오늘 날짜. 게임을 켜 둔 채 자정이 지나면 함께 바뀐다
    public static DateTime Today => Now.Date;

    // Play를 시작할 때마다 받아 둔 시각을 비운다. 프로젝트가 도메인 리로드를 꺼 두어 정적 값이 이전 Play에서 남기 때문이다
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        _serverTime = default;
        _receivedAt = 0;
        IsSynced = false;
    }

    // 서버에서 지금 시각을 받아 담는다. 받았으면 true를 돌려준다
    public static async UniTask<bool> SyncAsync()
    {
        // 1. 서버에 지금 시각을 묻고 답이 올 때까지 기다린다
        ServerResponse response = await ServerApi.GetAsync("/time");

        // 2. 받지 못했으면 false를 돌려주고 끝낸다. 전에 받아 둔 시각이 있으면 그대로 쓴다
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"서버 시각을 받지 못했습니다: {response.StatusCode}");
            return false;
        }

        // 3. JSON에서 시각 글자만 꺼낸다
        ServerTime serverTime = JsonUtility.FromJson<ServerTime>(response.Body);

        // 4. 글자를 시각으로 읽고, 시간대를 뗀 시각만 남긴다
        _serverTime = DateTimeOffset.Parse(serverTime.now, CultureInfo.InvariantCulture).DateTime;

        // 5. 받은 순간을 적어 둔다. 게임을 켠 뒤 흐른 실제 시간이다
        _receivedAt = Time.realtimeSinceStartupAsDouble;
        IsSynced = true;
        return true;
    }
}
