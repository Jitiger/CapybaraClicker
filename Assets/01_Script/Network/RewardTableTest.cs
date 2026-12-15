using UnityEngine;

// 서버에서 출석 보상표를 받아 Console에 찍어 보는 확인용 스크립트
public class RewardTableTest : MonoBehaviour
{
    private async void Start()
    {
        // 1. 서버에 보상표를 달라고 요청하고 응답을 기다린다.
        ServerResponse response = await ServerApi.GetAsync("/tables/attendance_reward");

        // 2. 받지 못했으면 까닭을 남기고 끝낸다.
        if (!response.IsSuccess)
        {
            Debug.LogError($"보상표를 받지 못했습니다: {response.StatusCode}, {response.Body}");
            return;
        }

        // 3. 서버가 rewards라는 이름을 붙여 보내므로 받은 본문을 그대로 읽는다.
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);

        // 5. 보상을 한 줄씩 찍는다.
        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log("----------------------------");
            Debug.Log($"{reward.day}일차: {reward.type} {reward.amount}");
        }
    }
}
