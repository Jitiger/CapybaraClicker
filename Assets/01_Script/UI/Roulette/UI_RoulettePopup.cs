using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 창을 그리는 UI 클래스. 6칸의 보상과 남은 횟수를 맞추고, 당첨 칸이 Pin 아래에 오도록 Wheel을 돌린다(ADR-7).
public class UI_RoulettePopup : MonoBehaviour
{
    // 돌릴 수 있을 때 보여 주는 문구.
    private const string ReadyMessage = "룰렛을 돌려 젬을 받으세요.";

    // 오늘 횟수를 모두 썼을 때 보여 주는 문구.
    private const string SoldOutMessage = "오늘 횟수를 모두 썼어요. 내일 또 오세요!";

    // 프리팹에서 잰 값이다. 0번 칸은 Wheel 안에서 120도 자리에 있고, 칸 번호가 하나 오를 때마다 60도씩 돌아간다.
    private const float FirstSlotAngle = 120f;

    // Pin은 Wheel의 위쪽을 가리킨다. 당첨 칸을 이 각도로 가져와야 한다.
    private const float PinAngle = 90f;

    [SerializeField] private RectTransform _wheel;
    [SerializeField] private TextMeshProUGUI[] _amountTexts;
    [SerializeField] private Button _spinButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;

    [Header("회전 연출")]
    [SerializeField] private float _spinDuration = 3f;
    [SerializeField] private int _spinTurns = 5;

    private readonly SpinRouletteUseCase _spinUseCase = new SpinRouletteUseCase();

    // Start가 끝나기 전에는 갱신하지 않으려고 둔 표시.
    private bool _isReady;

    // Wheel이 도는 중인지. 도는 동안에는 남은 횟수만 바꾸고 결과 문구와 버튼은 건드리지 않는다(ADR-7).
    private bool _isSpinning;

    private Tween _spinTween;

    // 지금 돌고 있는 Wheel의 각도와 멈출 각도.
    private float _spinAngle;
    private float _targetAngle;

    // 이번 돌리기에서 받은 보상. 회전이 끝난 뒤 문구에 적는다.
    private Currency _spinReward;

    // 지금 MessageText에 적을 문구. 회전이 끝나는 순간에만 결과 문구로 바뀐다.
    private string _message = ReadyMessage;

    private void Start()
    {
        // 버튼 누름을 코드에서 잇는다. 프리팹에는 연결이 비어 있다.
        if (_spinButton != null)
        {
            _spinButton.onClick.AddListener(OnSpinButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(Close);
        }

        // 상태가 바뀔 때마다 다시 그리도록 구독한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;
        }

        // 칸의 개수 글은 데이터 에셋의 값으로 덮어쓴다. 프리팹에 박힌 임시 글은 믿지 않는다(ADR-10).
        SetAmountTexts();

        // 처음 열릴 때 지금 값으로 한 번 맞춘다.
        _isReady = true;
        SetIdleMessage();
        Refresh();
    }

    private void OnEnable()
    {
        // 닫아 둔 사이 날짜가 바뀌었을 수 있으므로 열릴 때마다 지금 값으로 다시 맞춘다.
        if (_isReady)
        {
            SetIdleMessage();
            Refresh();
        }
    }

    private void OnDisable()
    {
        // 회전 중에 다른 경로로 창이 꺼지면 연출을 끊고 Wheel을 당첨 각도에 맞춘다(ADR-7).
        // 보상과 횟수는 이미 끝나 있으므로 표시만 제자리로 돌리면 된다.
        if (!_isSpinning)
        {
            return;
        }

        StopSpin();
    }

    private void OnDestroy()
    {
        // 사라질 때 구독을 푼다. 매니저가 먼저 사라졌을 수 있으니 확인한다.
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }

        // 남은 연출을 끊는다.
        _spinTween?.Kill();
        _spinTween = null;
    }

    public void Open()
    {
        // 창을 켠다. 켜지는 순간 OnEnable이 지금 값으로 다시 맞춘다.
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
    }

    private void OnSpinButtonClicked()
    {
        // 이미 돌고 있으면 연타를 받지 않는다.
        if (_isSpinning)
        {
            return;
        }

        // Execute 안에서 변경 이벤트가 나므로, 결과 문구가 미리 보이지 않게 먼저 켜 둔다(ADR-8).
        _isSpinning = true;
        SetButtonsInteractable(false);

        // 돌리기는 UseCase에 넘긴다. 뽑기·기록·저장·지급이 이 한 번의 호출에서 끝난다.
        if (!_spinUseCase.Execute(out int slotIndex))
        {
            // 돌리지 못했으면 켜 둔 표시를 되돌린다.
            _isSpinning = false;
            Refresh();
            return;
        }

        // 회전이 끝난 뒤 적을 보상을 읽어 둔다.
        _spinReward = RouletteManager.Instance.GetSlot(slotIndex).ToCurrency();

        // 당첨 칸이 Pin 아래에 오도록 돌린다.
        StartSpin(slotIndex);
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 도는 중이면 결과 문구를 지키고 남은 횟수만 바꾼다(ADR-7).
        if (!_isSpinning)
        {
            SetIdleMessage();
        }

        Refresh();
    }

    private void StartSpin(int slotIndex)
    {
        // Wheel이 연결되지 않았으면 연출 없이 결과만 보인다.
        if (_wheel == null)
        {
            FinishSpin();
            return;
        }

        // 멈출 각도를 정하고, 멈춘 각도에서 이어서 여러 바퀴를 더 돈다.
        _targetAngle = GetTargetAngle(slotIndex);
        _spinAngle = Mathf.Repeat(_wheel.localEulerAngles.z, 360f);
        float distance = Mathf.Repeat(_targetAngle - _spinAngle, 360f) + 360f * _spinTurns;

        // 서서히 느려지며 멈춘다. 창이 사라지면 트윈도 함께 사라지게 묶어 둔다.
        _spinTween?.Kill();
        _spinTween = DOTween.To(() => _spinAngle, SetWheelAngle, _spinAngle + distance, _spinDuration)
            .SetEase(Ease.OutCubic)
            .SetLink(gameObject)
            .OnComplete(FinishSpin);
    }

    private void StopSpin()
    {
        // 연출을 끊고 Wheel을 당첨 각도에 정확히 맞춘 뒤 돌고 있다는 표시를 푼다.
        _spinTween?.Kill();
        _spinTween = null;
        SetWheelAngle(_targetAngle);
        _isSpinning = false;
    }

    private void FinishSpin()
    {
        // 돌기가 끝났으므로 표시를 풀고 각도를 깔끔한 값으로 맞춘다.
        _spinTween = null;
        SetWheelAngle(_targetAngle);
        _isSpinning = false;

        // 마지막 횟수를 쓴 돌림이면 결과 대신 "모두 썼다"는 문구를 보인다(ADR 미결 4).
        bool isSoldOut = RouletteManager.Instance == null || RouletteManager.Instance.RemainingCount <= 0;
        _message = isSoldOut ? SoldOutMessage : GetRewardMessage(_spinReward);
        Refresh();
    }

    private void SetWheelAngle(float angle)
    {
        // 트윈이 주는 각도를 Wheel에 그대로 적용한다. Ring과 Pin, Hub는 Wheel 밖에 있어 함께 돌지 않는다.
        _spinAngle = angle;
        if (_wheel != null)
        {
            _wheel.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void Refresh()
    {
        // 매니저가 없으면 그릴 값이 없다.
        if (RouletteManager.Instance == null)
        {
            return;
        }

        // 남은 횟수는 돌리자마자 깎인 값으로 바꾼다. 화면은 날짜를 모른다(ADR-3).
        int remainingCount = RouletteManager.Instance.RemainingCount;
        if (_remainingText != null)
        {
            _remainingText.text = $"남은 횟수: {remainingCount}/{RouletteManager.Instance.DailySpinCount}";
        }

        // 도는 동안에는 버튼과 문구를 건드리지 않는다. 멈춘 뒤에 한 번에 맞춘다(ADR-7).
        if (_isSpinning)
        {
            return;
        }

        // 다시 돌릴 수 있을 때만 버튼을 누를 수 있고, 닫기는 멈춘 뒤 언제나 누를 수 있다.
        SetButtonsInteractable(true);

        if (_messageText != null)
        {
            _messageText.text = _message;
        }
    }

    private void SetButtonsInteractable(bool isStopped)
    {
        // 회전 중에는 둘 다 잠근다. 멈춰 있을 때 돌리기는 남은 횟수에 따라 갈린다(ADR 미결 3).
        if (_spinButton != null)
        {
            _spinButton.interactable = isStopped && _spinUseCase.CanExecute();
        }

        if (_closeButton != null)
        {
            _closeButton.interactable = isStopped;
        }
    }

    private void SetIdleMessage()
    {
        // 돌고 있지 않을 때의 문구는 남은 횟수로만 갈린다.
        bool canSpin = RouletteManager.Instance != null && RouletteManager.Instance.RemainingCount > 0;
        _message = canSpin ? ReadyMessage : SoldOutMessage;
    }

    private void SetAmountTexts()
    {
        // 칸마다 데이터 에셋의 개수를 적는다. 큰 숫자는 짧은 모양으로 적는다.
        if (_amountTexts == null || RouletteManager.Instance == null)
        {
            return;
        }

        for (int index = 0; index < _amountTexts.Length; index++)
        {
            if (_amountTexts[index] != null)
            {
                _amountTexts[index].text = RouletteManager.Instance.GetSlot(index).ToCurrency().ToFormattedString();
            }
        }
    }

    private static float GetTargetAngle(int slotIndex)
    {
        // 칸이 놓인 각도만큼 되돌리면 그 칸이 Pin 아래로 온다.
        float slotAngle = FirstSlotAngle + 360f / Roulette.SlotCount * slotIndex;
        return Mathf.Repeat(PinAngle - slotAngle, 360f);
    }

    private static string GetRewardMessage(Currency reward)
    {
        // 받은 보상을 한 줄로 적는다. 이번 기획의 보상은 모두 젬이다.
        string name = reward.Type == CurrencyType.Gem ? "젬을" : "골드를";
        return $"+{reward.ToFormattedString()} {name} 받았어요!";
    }
}
