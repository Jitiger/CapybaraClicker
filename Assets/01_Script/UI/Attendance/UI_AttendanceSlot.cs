using TMPro;
using UnityEngine;

// 출석 팝업의 칸 하나를 그리는 UI 클래스. 일차와 보상을 적고 받음·받을 수 있음·대기 세 모습을 바꾼다.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private int _day;
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _check;

    public int Day => _day;

    // 이 칸의 보상을 글로 적는다. 기획 값이 바뀌어도 화면이 따라오게 한다.
    public void SetReward(Currency reward)
    {
        // 일차와 보상을 한 글로 적는다. 칸 아래의 Amount는 이 글상자(Day)에 Linked로 묶인 흘림 칸이라
        // 넘친 둘째 줄이 저절로 흘러 들어간다. 그래서 Amount에는 따로 적지 않는다.
        if (_dayText != null)
        {
            _dayText.text = $"{_day}일차\n+{reward.ToFormattedString()} {GetCurrencyName(reward.Type)}";
        }
    }

    // 받았는지, 받을 수 있는지에 따라 칸의 모습을 바꾼다.
    public void SetState(bool isClaimed, bool isReady)
    {
        // 받은 칸에만 체크 표시를 덮는다.
        if (_check != null)
        {
            _check.SetActive(isClaimed);
        }

        // 받을 수 있는 칸에만 테두리를 밝힌다.
        if (_highlight != null)
        {
            _highlight.SetActive(isReady);
        }
    }

    private static string GetCurrencyName(CurrencyType type)
    {
        // 재화 종류를 화면에 적는 이름으로 바꾼다.
        return type == CurrencyType.Gem ? "젬" : "골드";
    }
}
