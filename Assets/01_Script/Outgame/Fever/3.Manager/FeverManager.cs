using System;
using UnityEngine;

// 피버 상태를 들고 시간을 흘려 보내며, 바뀔 때마다 알리는 싱글톤 클래스.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _specTable;

    private Fever _fever;

    // 지금 피버 상태. 읽기만 할 수 있다.
    public IReadOnlyFever Fever => _fever;

    // 게이지나 피버 상태가 바뀔 때마다 호출되는 이벤트(ADR-5).
    public event Action<IReadOnlyFever> OnFeverChanged;

    protected override void OnAwake()
    {
        // 기획 값 에셋이 연결되지 않았으면 시작할 수 없다.
        if (_specTable == null)
        {
            throw new InvalidOperationException("FeverSpecSO가 연결되지 않았습니다.");
        }

        // 기획 값으로 피버를 만든다. 값이 규칙을 어겼으면 여기서 예외가 난다(ADR-6).
        _fever = new Fever(_specTable.Spec);
    }

    public bool TryCharge()
    {
        // 손 클릭 한 번을 모은다. 피버 중이라 모으지 못했으면 알리지 않는다.
        if (_fever == null || !_fever.TryCharge())
        {
            return false;
        }

        // 바뀐 상태를 알린다.
        OnFeverChanged?.Invoke(_fever);
        return true;
    }

    private void Update()
    {
        // 이번 프레임에 흐른 만큼 남은 시간을 줄이고, 바뀌었을 때만 알린다(ADR-4).
        if (_fever != null && _fever.Tick(Time.deltaTime))
        {
            OnFeverChanged?.Invoke(_fever);
        }
    }
}
