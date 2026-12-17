using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

// 재화 잔액과 업그레이드 레벨을 PlayerData 한 덩어리로 들고, 서버의 /player API로 한 번에 주고받는 저장소.
// 두 저장 약속을 함께 구현해 재화 매니저와 업그레이드 매니저가 같은 저장소를 쓰게 한다.
public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 진행 데이터를 읽고 쓰는 서버 주소.
    private const string PlayerPath = "/player";

    // 잃으면 되돌릴 수 없어 바뀌는 즉시 보내는 재화.
    private const CurrencyType HardCurrencyType = CurrencyType.Gem;

    // 서버에서 받아 들고 있는 진행 데이터.
    private PlayerData _data = new PlayerData();

    // 바뀐 값을 언제 보낼지 정하는 방식과 기다리는 시간.
    private readonly PlayerDataSaveMode _saveMode;
    private readonly float _saveIntervalSeconds;

    // 마지막으로 보낸 뒤 바뀐 것이 있으면 true다. 바뀐 것이 없으면 요청을 보내지 않는다.
    private bool _isDirty;

    // 젬처럼 바로 보내야 하는 값이 바뀌어 이번 프레임에 보내야 하면 true다.
    private bool _needsImmediateSave;

    // 주기 저장은 보낸 뒤로, 디바운스는 마지막으로 바뀐 뒤로 흐른 시간을 센다.
    private float _elapsedSeconds;

    // 보내 놓고 답을 기다리는 중이면 true다. 그동안 또 보내지 않는다.
    private bool _isSending;

    // 로그인할 때 받은 토큰. 서버는 이 토큰을 보고 누구의 진행 데이터인지 가려낸다.
    private readonly string _accessToken;

    public ServerPlayerDataRepository(PlayerDataSaveMode saveMode, float saveIntervalSeconds, string accessToken)
    {
        _saveMode = saveMode;
        _saveIntervalSeconds = saveIntervalSeconds;
        _accessToken = accessToken;
    }

    // 서버에 저장해 둔 진행 데이터를 통째로 받아 들고 있는다.
    public async UniTask LoadAsync()
    {
        // 1. 진행 데이터를 읽는다.
        ServerResponse response = await ServerApi.GetAsync(PlayerPath, _accessToken);

        // 2. 불러오기에 실패하면 게임을 시작하지 않는다. 빈 데이터로 시작하면 다음 저장 때 서버의 데이터를 덮어쓴다.
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"진행 데이터를 불러오지 못했습니다. ({response.StatusCode})");
        }

        // 3. 받은 JSON을 PlayerData로 바꾼다. JsonUtility는 딕셔너리를 지원하지 않아 Newtonsoft.Json을 쓴다.
        try
        {
            _data = JsonConvert.DeserializeObject<PlayerData>(response.Body) ?? new PlayerData();
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"진행 데이터를 읽지 못했습니다. {exception.Message}", exception);
        }

        // 4. 서버가 빈 값을 보냈어도 뒤에서 바로 쓸 수 있게 비어 있지 않은 딕셔너리로 맞춰 둔다.
        _data.currencies ??= new Dictionary<CurrencyType, double>();
        _data.upgrades ??= new Dictionary<UpgradeType, int>();

        // 5. 방금 받은 값이므로 보낼 것이 없다.
        _isDirty = false;
        _needsImmediateSave = false;
        _elapsedSeconds = 0f;
    }

    // 매니저가 프레임마다 부른다. 저장할 때가 되었는지 보고, 때가 되면 보낸다.
    public void Tick(float deltaTime)
    {
        // 1. 젬처럼 잃으면 안 되는 값이 바뀌었으면 방식과 상관없이 이번 프레임에 보낸다.
        if (_needsImmediateSave)
        {
            Send();
            return;
        }

        // 2. 주기 저장은 바뀌었는지와 상관없이 시간을 센다.
        if (_saveMode == PlayerDataSaveMode.Periodic)
        {
            _elapsedSeconds += deltaTime;
            if (_elapsedSeconds < _saveIntervalSeconds)
            {
                return;
            }

            // 정해진 때가 되었다. 바뀐 것이 있을 때만 보낸다.
            _elapsedSeconds = 0f;
            if (_isDirty)
            {
                Send();
            }

            return;
        }

        // 3. 디바운스는 바뀐 뒤로만 센다. 바뀐 것이 없으면 셀 것도 없다.
        if (!_isDirty)
        {
            return;
        }

        _elapsedSeconds += deltaTime;
        if (_elapsedSeconds >= _saveIntervalSeconds)
        {
            Send();
        }
    }

    public Currency Load(CurrencyType type)
    {
        // 저장한 적이 없는 재화는 0부터 시작한다.
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        // 같은 종류의 잔액을 덮어쓴다.
        _data.currencies[currency.Type] = currency.Amount;

        // 젬은 그 프레임에 바로 보내고, 골드는 모아서 보낸다.
        MarkDirty(currency.Type == HardCurrencyType);
    }

    public int LoadLevel(UpgradeType type)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        return _data.upgrades.GetValueOrDefault(type);
    }

    public void SaveLevel(UpgradeType type, int level)
    {
        // 같은 종류의 레벨을 덮어쓴다.
        _data.upgrades[type] = level;

        // 업그레이드에는 젬으로 사는 것이 섞여 있고 잃으면 되돌릴 수 없으므로 바로 보낸다.
        MarkDirty(immediately: true);
    }

    private void MarkDirty(bool immediately)
    {
        // 바뀐 것이 있다고 표시한다.
        _isDirty = true;

        // 바로 보내야 하면 표시만 해 두고, 실제로 보내는 일은 이번 프레임의 Tick이 맡는다.
        // 한 프레임에 젬과 레벨이 함께 바뀌어도 요청은 한 번만 나간다.
        if (immediately)
        {
            _needsImmediateSave = true;
            return;
        }

        // 디바운스는 값이 바뀔 때마다 기다리는 시간을 처음부터 다시 센다.
        if (_saveMode == PlayerDataSaveMode.Debounce)
        {
            _elapsedSeconds = 0f;
        }
    }

    private void Send()
    {
        // 앞서 보낸 요청의 답을 기다리는 중이면 지금은 보내지 않는다. 바뀐 표시는 남으므로 다음 차례에 보낸다.
        if (_isSending)
        {
            return;
        }

        // 보내기로 했으므로 표시와 시간을 비운다.
        _isDirty = false;
        _needsImmediateSave = false;
        _elapsedSeconds = 0f;

        // 답을 기다리지 않고 넘어간다. 저장하는 동안에도 클릭이 멈추지 않는다.
        SendAsync().Forget();
    }

    private async UniTask SendAsync()
    {
        _isSending = true;

        try
        {
            // 들고 있는 진행 데이터를 통째로 보낸다.
            string json = JsonConvert.SerializeObject(_data);
            ServerResponse response = await ServerApi.PostAsync(PlayerPath, json, _accessToken);

            // 저장하지 못했으면 경고를 남기고 다음 차례에 다시 보내도록 표시해 둔다.
            if (!response.IsSuccess)
            {
                Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
                _isDirty = true;
            }
        }
        finally
        {
            _isSending = false;
        }
    }
}
