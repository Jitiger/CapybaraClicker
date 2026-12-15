using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

// 게임 코드에도 AttendanceReward가 있어, 연습용 두 클래스와 같은 Practice 안에 둔다.
namespace Practice
{
    // 서버에서 출석 보상표를 JSON으로 받아 C# 객체로 읽는 연습 스크립트
    public class RewardRequestPractice : MonoBehaviour
    {
        [SerializeField] private string _url = "http://127.0.0.1:8000/tables/attendance_reward";

        private void Start()
        {
            StartCoroutine(GetRewards());
        }

        private IEnumerator GetRewards()
        {
            // 주소로 GET 요청을 만든다
            using UnityWebRequest request = UnityWebRequest.Get(_url);

            // 요청을 보내고 응답이 올 때까지 기다린다
            yield return request.SendWebRequest();

            // 실패했으면 상태 코드와 서버가 보낸 본문을 남기고 끝낸다
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"보상표를 받지 못했습니다: {request.responseCode}, {request.downloadHandler.text}");
                yield break;
            }

            // JsonUtility는 맨 바깥이 목록인 JSON을 읽지 못하므로 {"rewards": …}로 감싼다
            string json = $"{{\"rewards\":{request.downloadHandler.text}}}";

            // 받은 JSON을 C# 객체로 바꾼다
            AttendanceRewardTable table = JsonUtility.FromJson<AttendanceRewardTable>(json);

            // 칸의 순서가 아니라 이름으로 값을 꺼낸다
            foreach (AttendanceReward reward in table.rewards)
            {
                Debug.Log($"{reward.day}일차 보상: {reward.type} {reward.amount}");
            }
        }
    }
}
