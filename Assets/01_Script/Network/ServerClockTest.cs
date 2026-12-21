using System;
using UnityEngine;

// 기기 시각과 서버 시각을 Console에 나란히 찍어 보는 연습 스크립트
public class ServerClockTest : MonoBehaviour
{
    private async void Start()
    {
        // 1. 서버 시각을 받는다. 받지 못했으면 끝낸다
        bool isSynced = await ServerClock.SyncAsync();
        if (!isSynced)
        {
            return;
        }

        // 2. 기기의 시계와 서버의 시계를 나란히 찍는다
        Debug.Log($"기기: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Debug.Log($"서버: {ServerClock.Now:yyyy-MM-dd HH:mm:ss}");
    }
}
