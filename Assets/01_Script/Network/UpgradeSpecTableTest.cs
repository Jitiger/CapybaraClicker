using UnityEngine;

// 서버에서 업그레이드 스펙 표를 받아 Console에 찍어 보는 확인용 스크립트
public class UpgradeSpecTableTest : MonoBehaviour
{
    private async void Start()
    {
        // 1. 서버에 업그레이드 스펙 표를 달라고 요청하고 응답을 기다린다.
        ServerResponse response = await ServerApi.GetAsync("/tables/upgrade_specs");

        // 2. 받지 못했으면 까닭을 남기고 끝낸다.
        if (!response.IsSuccess)
        {
            Debug.LogError($"업그레이드 스펙을 받지 못했습니다: {response.StatusCode}, {response.Body}");
            return;
        }

        // 3. 서버가 specs라는 이름을 붙여 보내므로 받은 본문을 그대로 DTO로 읽는다.
        UpgradeSpecTableDTO table = JsonUtility.FromJson<UpgradeSpecTableDTO>(response.Body);

        // 4. 스펙을 한 줄씩 찍는다.
        foreach (UpgradeSpecDTO spec in table.specs)
        {
            Debug.Log($"{spec.display_name}({spec.type}): {spec.cost_currency_type} {spec.base_cost}부터 ×{spec.cost_growth_rate}, 효과 +{spec.effect_per_level}, 최대 {spec.max_level}레벨");
        }
    }
}
