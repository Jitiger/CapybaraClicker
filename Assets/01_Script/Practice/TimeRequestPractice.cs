using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// 서버의 시각을 받아 이 컴퓨터의 시각과 나란히 찍는 연습 스크립트
public class TimeRequestPractice : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/time";

    private void Start()
    {
        StartCoroutine(GetTime());
    }

    private IEnumerator GetTime()
    {
        // 주소로 GET 요청을 만들고, 응답이 올 때까지 기다린다
        using UnityWebRequest request = UnityWebRequest.Get(_url);
        yield return request.SendWebRequest();

        // 실패했으면 상태 코드를 남기고 끝낸다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"서버 시간을 받지 못했습니다: {request.responseCode}");
            yield break;
        }

        // 받은 JSON을 ServerTime 객체로 바꾼다
        ServerTime serverTime = JsonUtility.FromJson<ServerTime>(request.downloadHandler.text);

        // 서버의 시각과 이 컴퓨터의 시각을 같은 모양으로 찍는다
        Debug.Log($"서버 시간: {serverTime.now}");
        Debug.Log($"기기 시간: {DateTimeOffset.Now:yyyy-MM-ddTHH:mm:sszzz}");
    }
}
