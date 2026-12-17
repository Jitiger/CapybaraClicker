using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 로그인한 뒤 서버에서 진행 데이터를 받아 두고, 재화·업그레이드 매니저가 함께 쓸 저장소 하나를 들고 있는 싱글톤 클래스.
// 씬이 바뀌어도 남아 있어야 하므로 LoginScene의 루트에 둔다.
public class PlayerDataManager : SingletonBehaviour<PlayerDataManager>
{
    [SerializeField] private PlayerDataSaveMode _saveMode = PlayerDataSaveMode.Periodic;

    // 주기 저장은 이 시간마다, 디바운스는 마지막 변경 뒤 이 시간이 지나면 보낸다.
    [SerializeField] private float _saveIntervalSeconds = 3f;

    // 진행 데이터를 받아 보는 횟수. 실패해도 이 횟수까지 다시 해 본다.
    [SerializeField] private int _maxLoadAttempts = 3;

    // 다시 해 보기 전에 쉬는 시간.
    [SerializeField] private float _retryDelaySeconds = 1f;

    // 재화와 업그레이드를 함께 저장하는 저장소. 불러오기에 성공해야 만들어진다.
    private ServerPlayerDataRepository _repository;

    // 재화 매니저가 쓸 저장소. 재화 쪽 약속으로만 내보낸다.
    public ICurrencyRepository CurrencyRepository => _repository;

    // 업그레이드 매니저가 쓸 저장소. 업그레이드 쪽 약속으로만 내보낸다.
    public IUpgradeRepository UpgradeRepository => _repository;

    // 진행 데이터를 받아 두었으면 true다.
    public bool IsLoaded => _repository != null;

    protected override void OnAwake()
    {
        // 진행 데이터는 LoginScene에서 받고 두 매니저는 GameScene에 있으므로, 씬이 바뀌어도 파괴하지 않는다.
        DontDestroyOnLoad(gameObject);
    }

    // 진행 데이터를 받아 저장소를 만든다. 실패하면 정해진 횟수만큼 다시 해 보고, 그래도 안 되면 예외를 던진다.
    // 토큰은 로그인한 화면이 넘겨준다. 매니저끼리 서로 부르지 않기 위해서다.
    public async UniTask LoadAsync(string accessToken)
    {
        Exception lastFailure = null;

        for (int attempt = 1; attempt <= _maxLoadAttempts; attempt++)
        {
            try
            {
                // 1. 새 저장소를 만들어 진행 데이터를 받는다. 다 받은 뒤에야 바깥에 내보낸다.
                ServerPlayerDataRepository repository = new ServerPlayerDataRepository(_saveMode, _saveIntervalSeconds, accessToken);
                await repository.LoadAsync();
                _repository = repository;
                return;
            }
            catch (InvalidOperationException exception)
            {
                // 2. 실패한 이유를 남겨 두고 몇 번째였는지 알린다.
                lastFailure = exception;
                Debug.LogWarning($"진행 데이터를 불러오지 못했습니다. ({attempt}/{_maxLoadAttempts}회) {exception.Message}");
            }

            // 3. 마지막 차례가 아니면 잠시 쉬었다가 다시 해 본다.
            if (attempt < _maxLoadAttempts)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(_retryDelaySeconds));
            }
        }

        // 4. 끝까지 실패하면 부른 쪽이 알 수 있도록 예외를 던진다.
        throw new InvalidOperationException($"진행 데이터를 {_maxLoadAttempts}번 시도했지만 불러오지 못했습니다.", lastFailure);
    }

    private void LateUpdate()
    {
        // 그 프레임에 바뀐 값을 모두 받은 뒤에 저장할 때가 되었는지 저장소에 알려 준다.
        if (_repository == null)
        {
            return;
        }

        _repository.Tick(Time.deltaTime);
    }
}
