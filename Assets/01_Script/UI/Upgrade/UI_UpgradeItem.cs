using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 패널의 한 줄을 그리고, 구매 버튼을 PurchaseUpgradeUseCase와 잇는 UI 클래스.
public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUseCase;

    private void Start()
    {
        // 구매 유스케이스를 만들고 버튼에 잇는다.
        _purchaseUseCase = new PurchaseUpgradeUseCase();
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        // 업그레이드와 재화가 바뀔 때 다시 그리도록 구독한다.
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        // 처음 한 번 그린다.
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼과 이벤트 구독을 해제한다.
        _buyButton.onClick.RemoveListener(OnBuyButtonClicked);

        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= OnCurrencyChanged;
        }
    }

    private void OnBuyButtonClicked()
    {
        // 구매는 유스케이스에 맡긴다. 성공하면 이벤트로 다시 그려진다.
        _purchaseUseCase.Execute(_type);
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 업그레이드가 바뀌었을 때만 다시 그린다.
        if (upgrade.Type == _type)
        {
            Refresh();
        }
    }

    private void OnCurrencyChanged(Currency balance)
    {
        // 잔액이 바뀌면 살 수 있는지가 달라지므로 다시 그린다.
        Refresh();
    }

    private void Refresh()
    {
        // 이 줄의 업그레이드를 읽는다.
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(_type);

        // 레벨, 이름, 지금 효과를 넣은 설명을 적는다.
        _levelText.text = $"Lv.{upgrade.Level}";
        _nameText.text = upgrade.Spec.DisplayName;
        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 비용을 적는다.
        _costText.text = upgrade.IsMaxLevel ? "MAX" : upgrade.Cost.ToFormattedString();

        // 살 수 있을 때만 버튼을 켠다.
        _buyButton.interactable = _purchaseUseCase.CanExecute(_type);
    }
}
