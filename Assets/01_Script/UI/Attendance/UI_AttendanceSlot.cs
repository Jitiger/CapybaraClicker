using TMPro;
using UnityEngine;

// 출석 창의 칸 하나를 그리는 UI 클래스. 일차와 보상을 적고 받음·오늘 받을 칸·대기 세 모습을 바꾼다.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private int _day;
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject[] _effects;

    public int Day => _day;

    public void SetReward(Currency reward)
    {
        // 일차와 보상을 한 글로 적는다. 칸 아래의 Amount는 이 글상자(Day)에 Linked로 묶인 흘림 칸이라
        // 넘친 둘째 줄이 저절로 흘러 들어간다. 그래서 Amount에는 따로 적지 않는다.
        if (_dayText != null)
        {
            _dayText.text = $"{_day}일차\n+{reward.ToFormattedString()} {GetCurrencyName(reward.Type)}";
        }
    }

    public void SetState(bool isChecked, bool isReady)
    {
        // 받은 칸에만 체크와 회색 덮개를 켠다.
        if (_check != null)
        {
            _check.SetActive(isChecked);
        }

        // 오늘 받을 칸에만 테두리를 밝힌다.
        if (_highlight != null)
        {
            _highlight.SetActive(isReady);
        }
    }

    public void HideEffects()
    {
        // 이번에는 수령 연출을 넣지 않으므로 프리팹에 켜져 있던 것을 끈다(ADR-7).
        if (_effects == null)
        {
            return;
        }

        foreach (GameObject effect in _effects)
        {
            if (effect != null)
            {
                effect.SetActive(false);
            }
        }
    }

    private static string GetCurrencyName(CurrencyType type)
    {
        // 재화 종류를 화면에 적는 이름으로 바꾼다.
        return type == CurrencyType.Gem ? "젬" : "골드";
    }
}
