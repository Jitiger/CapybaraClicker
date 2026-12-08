# 이슈 1. 출석 창을 열고 7일 보상 보기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 1, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

| 파일 | 내용 |
| --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | 엔티티 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` | 읽기 전용 약속 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` | 저장소 약속 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IDateProvider.cs` | 날짜 공급 약속 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/DeviceDateProvider.cs` | 기기 날짜 구현(ADR-1) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` | 보상 한 줄(직렬화용) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` | 보상 표와 검사(ADR-2) |
| `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` | 저장소 구현 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 매니저 |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | 유스케이스 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs`, `UI_AttendanceButton.cs` | 화면(이름은 추천) |
| `Assets/01_Script/Tests/Editor/Attendance/` | 테스트 자리 |
| `Assets/07_Data/AttendanceRewardTable.asset` | 정의서 3장의 7칸 값. 테스트를 받은 뒤 사용자가 Editor에서 만든다 |

### 선언 (본문 없음)

```csharp
// ── 4.Domain ──
// 출석 상태 하나(받은 칸 수, 마지막 수령 날짜)와 읽기 규칙을 가진 엔티티. 규칙은 오늘 날짜를 인자로 받는다.
public class Attendance : IReadOnlyAttendance
{
    public const int DayCount = 7;                 // 한 바퀴의 칸 수

    public int ClaimedCount { get; private set; }  // 0~7
    public DateTime? LastClaimDate { get; private set; } // 시각 없는 날짜, 없으면 null

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null);

    public bool CanClaim(DateTime today);
    public int? GetClaimableDay(DateTime today);   // 1~7, 오늘 받았으면 null
    public int GetCheckedCount(DateTime today);
}

// 출석을 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }
    bool CanClaim(DateTime today);
    int? GetClaimableDay(DateTime today);
    int GetCheckedCount(DateTime today);
}

public interface IAttendanceRepository
{
    // 저장된 출석 상태를 돌려준다. 값이 없으면 0칸, 날짜 없음이다.
    Attendance Load();
}

public interface IDateProvider
{
    DateTime Today { get; }   // 시각 없는 오늘 날짜
}

public class DeviceDateProvider : IDateProvider
{
    public DateTime Today { get; }   // 기기 시계의 오늘
}

// 보상 한 줄. 종류와 수량을 직렬화 필드로 가진다(UpgradeSpec과 같은 방식).
[Serializable]
public class AttendanceReward
{
    public CurrencyType Type { get; }
    public double Amount { get; }
}

// 7칸 보상 기획 값 표 ScriptableObject. 읽기만 한다.
public class AttendanceRewardTableSO : ScriptableObject
{
    public IReadOnlyList<AttendanceReward> Rewards { get; }

    // day(1~7)칸의 보상.
    public Currency GetReward(int day);

    // 틀린 점을 모두 모아 돌려준다. 비어 있으면 통과다.
    public static IReadOnlyList<string> Validate(AttendanceRewardTableSO table);
}

// ── 5.Repository ──
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public PlayerPrefsAttendanceRepository(string email);
    public Attendance Load();
}

// ── 3.Manager (EditMode 테스트 대상 아님) ──
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;  // 이슈 1에서는 선언만, 발행은 이슈 2·4

    public IReadOnlyAttendance Current { get; }
    public bool CanClaim { get; }       // 읽을 때마다 오늘 날짜를 한 번 읽어 계산(ADR-3)
    public int? ClaimableDay { get; }
    public int CheckedCount { get; }
    public Currency GetReward(int day);

    protected override void Awake();
}

// ── 2.UseCase (EditMode 테스트 대상 아님) ──
public class ClaimAttendanceUseCase
{
    public bool CanExecute();    // Execute는 이슈 2
}
```

### 기존 변경

없다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Attendance` 생성자 | `claimedCount`가 0 미만이거나 7 초과 | `ArgumentOutOfRangeException`(메시지에 허용 범위 0~7) |
| `Attendance.CanClaim` | `LastClaimDate`가 `null`이거나 오늘이 아니다(과거·미래 모두) | `true` |
| `Attendance.CanClaim` | `LastClaimDate`가 오늘이다 | `false` |
| `GetClaimableDay` | 받을 수 없다(오늘 받음) | `null`(상태는 그대로) |
| `GetClaimableDay` | 받을 수 있다 | `ClaimedCount % 7 + 1` |
| `GetCheckedCount` | `ClaimedCount`가 7이고 오늘 받지 않았다(새 바퀴 첫 열람) | `0` |
| `GetCheckedCount` | 그 밖의 모든 경우 | `ClaimedCount` |
| `AttendanceRewardTableSO.GetReward` | `day`가 1~7 밖이거나 표 항목 수가 모자라다 | `ArgumentOutOfRangeException` |
| `AttendanceRewardTableSO.Validate` | `table`이 `null`(연결 안 됨) | 「연결되지 않았습니다」 한 줄이 든 목록 |
| `AttendanceRewardTableSO.Validate` | 항목 수가 7이 아니다 | 「항목 수가 7이어야 합니다(현재 N개)」가 든 목록 |
| `AttendanceRewardTableSO.Validate` | 수량이 0 이하(또는 NaN·무한대)인 항목이 있다 | 칸 번호와 이유가 든 목록 |
| `AttendanceRewardTableSO.Validate` | 종류가 Gold·Gem이 아닌 항목이 있다(예: `Count`) | 칸 번호와 이유가 든 목록 |
| `PlayerPrefsAttendanceRepository` 생성자 | 이메일이 `null`이거나 빈 문자열 | `ArgumentException`(`PlayerPrefsUpgradeRepository`와 같음) |
| `PlayerPrefsAttendanceRepository.Load` | 저장된 값이 없다 | `new Attendance()`(0칸, 날짜 없음) |
| `PlayerPrefsAttendanceRepository.Load` | 값이 깨졌다 | 이슈 5에서 정한다. 이슈 1은 다루지 않는다 |
| `AttendanceManager.Awake` | 보상 표 검사에서 틀린 점이 있다 | `InvalidOperationException`(틀린 점을 모두 붙임) |
| `AttendanceManager.Awake` | 로그인한 계정이 없다 | 경고 로그, `LoginScene` 열기, 기본 상태(0칸)로 둠 |
| `ClaimAttendanceUseCase.CanExecute` | — | `AttendanceManager.CanClaim`을 그대로 돌려준다 |

### 이슈·PRD가 정한 것과 추천해 정한 것(승인됨)

이슈·PRD가 정한 것:

- 엔티티가 날짜를 인자로 받고 `IDateProvider`를 들지 않는다(ADR-4).
- `DeviceDateProvider`는 `4.Domain`에 두고 Manager가 `Awake`에서 만든다(ADR-1).
- 보상 표 검사는 `AttendanceRewardTableSO`에 둔다(ADR-2).
- Manager가 파생 값을 내어 준다(ADR-3).
- 저장 키는 `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`다.
- `Load`는 한 번에 상태를 돌려준다(ADR-6).

추천해 정한 것:

- `Validate`는 던지지 않고 틀린 점의 목록을 돌려준다. Manager가 모아 한 번에 예외로 던진다.
- `LastClaimDate`는 `DateTime?`, 오늘 받을 칸은 `int?`(`null`이면 없음)다.
- 날짜는 시각을 무시하고 `.Date`로만 비교한다. 생성자도 `.Date`로 맞춰 저장한다.
- `ClaimedCount`는 0~7이다. 7칸을 받은 날 7이 되고 다음 수령 때 1로 돌아간다. 생성자가 이 범위를 검사한다.
- `7`은 `Attendance.DayCount` 상수 하나다. 보상 표 검사도 이 값을 쓴다.
- 새 이름 `AttendanceReward`, `GetClaimableDay`, `GetCheckedCount`, `Current`는 `prd.md` 5장 용어를 옮긴 것이다.
- 저장 날짜 형식은 `yyyy-MM-dd` 문자열이다.
- 테스트에서 보상 표는 `ScriptableObject.CreateInstance`와 `JsonUtility.FromJsonOverwrite`로 만든다.
- 보상 값 읽기 테스트는 실제 `AttendanceRewardTable.asset`을 읽는다.
