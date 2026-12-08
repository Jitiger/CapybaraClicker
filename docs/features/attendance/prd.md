# 출석체크 PRD

규칙과 화면의 근거는 `spec-fixed.md`다. 이 문서는 그 위에 **구조 결정(ADR)**과 **Out of Scope**를 더한 것이다. 구현을 맡길 때와 받은 것을 확인할 때는 이 문서 하나를 기준으로 쓴다.

**정의서(`spec-fixed.md`)와 다르면 이 문서를 따른다.**

## 정의서와 다른 곳 (정의서는 고치지 않았다)

| 다른 곳 | 정의서 | 이 문서 | 까닭 |
| --- | --- | --- | --- |
| `DeviceDateProvider`의 계층 | 7장 구조 초안은 `5.Repository` | `4.Domain` | ADR-1 |
| 엔티티가 날짜를 받는 방법 | 9장 "가짜 `IDateProvider`로 검증" | 규칙 메서드의 인자로 날짜 값을 직접 넘긴다 | ADR-4 |
| 끄는 연출의 목록 | 5장은 `Confetti`, `Sparkle`, `FxGlow`, `FxRays` | 여기에 `FxSparkle`을 더한다 | ADR-7 |
| 수령 순서 확인 | 9장은 EditMode 테스트 | Play로 확인한다 | 유스케이스가 싱글톤 Manager를 직접 부르므로 EditMode로 확인할 수 없다 |
| 깨진 저장값 복원 | 4장은 조용히 기본값으로 | 경고 로그를 한 줄 남긴다 | Out of Scope 확정 |

## 1. 개요

- **목적**: 매일 한 번 접속해 보상을 받는 이유를 만든다. 7칸이 한 바퀴이고 바퀴는 반복된다.
- **진입**: HUD의 출석 버튼(`AttendanceButton`)을 누르면 출석 창(`UI_AttendancePopup`)이 열린다. 로그인 직후 자동으로 열지 않는다.
- **핵심 규칙**(자세한 것은 `spec-fixed.md` 2장): 마지막 수령 날짜가 오늘이 아니면 받을 수 있다. 빠진 날이 있어도 1일차로 돌아가지 않는다. 7일차를 받은 날에는 7칸이 모두 체크로 보이고, 그다음 출석부터 새 바퀴가 시작된다.
- **성공 기준**(`spec-fixed.md` 10장):
  - Console에 컴파일 오류가 없다.
  - `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
  - EditMode 테스트가 모두 통과한다.
  - 세로 화면(1080×2400)에서 칸 3상태, 버튼, 메시지, `RedDot`을 확인한다.
  - 날짜가 걸린 동작은 기기 날짜를 바꿔 Play로 확인한다(날짜를 옮기는 디버그 도구는 넣지 않는다).

## 2. 사용자 스토리

- 플레이어로서, 매일 한 번 출석 창을 열어 오늘 받을 칸의 보상을 받고 싶다.
- 플레이어로서, 하루를 빠뜨려도 처음부터 다시 시작하지 않고 이어서 받고 싶다.
- 플레이어로서, 받을 보상이 남아 있는지 창을 열지 않고도 HUD의 `RedDot`으로 알고 싶다.
- 플레이어로서, 일주일을 다 채운 날에는 7칸이 모두 체크로 보이고 다음 날 새 바퀴가 시작되는 것을 보고 싶다.
- 기획자로서, 칸마다 줄 보상을 코드를 고치지 않고 데이터 에셋에서 바꾸고 싶다.
- 개발자로서, 날짜 판정을 한 곳에 모아 두어 나중에 서버가 날짜를 판정하게 바꿀 때 그 한 곳만 갈아 끼우고 싶다.

## 3. 기술 결정 (ADR)

`spec-fixed.md` 12장의 TODO 하나가 ADR 하나다.

### ADR-1. 오늘 날짜를 알려 주는 구현을 어느 계층에 두는가 (T1)

**상태: 확정**

- **Context**: 날짜 판정은 `IDateProvider` 한 곳으로 모으기로 했다(`spec-fixed.md` 7장). `.claude/rules/outgame.md`에서 Manager가 `OnAwake`에서 직접 만들 수 있는 것은 자기 도메인의 Repository 구현뿐이다. 기기 시계를 읽는 코드는 저장소가 아니다.
- **Decision**: `DeviceDateProvider`를 `IDateProvider` 옆 `4.Domain`에 두고, `AttendanceManager`가 `OnAwake`에서 만든다.
- **Alternatives**:
  - `5.Repository`에 둔다 — 이름과 자리는 그럴듯하지만 저장소가 아닌 것을 저장소 폴더에 넣게 되고, Manager가 만들 수 있는 예외의 범위도 넓어진다.
  - 규칙 문서에 예외를 더한다 — 기기 시계를 읽는 짧은 코드 하나 때문에 규칙 문서를 고칠 일이 아니다.
- **Consequences**: `DateTime.Now.Date`는 순수 .NET 코드라 Domain 조건에 맞고 규칙 문서를 고치지 않아도 된다. **단점**: 서버가 날짜를 판정하도록 바꾸면 서버를 부르는 구현은 Domain에 둘 수 없다. 그때 이 구현의 계층을 다시 정해야 한다. 이것을 알고 고른 것이다.

### ADR-2. 보상 표 검증 규칙을 어디에 두는가 (T2)

**상태: 확정**

- **Context**: 보상 표는 `Assets/07_Data/AttendanceRewardTable.asset`에 둔다. 항목 수 7, 수량 0 초과, 종류 Gold·Gem이라는 규칙을 시작할 때 검사해 예외로 알리기로 했다(`spec-fixed.md` 3장).
- **Decision**: 검증 규칙은 `AttendanceRewardTableSO`(Domain)에 두고, `AttendanceManager`가 시작할 때 불러 틀리면 어떤 규칙을 어겼는지 적은 예외를 던진다.
- **Alternatives**: Manager가 직접 검사한다 — 규칙이 `MonoBehaviour` 안에 있어 EditMode 테스트로 돌리기 어렵다.
- **Consequences**: 규칙 본체를 EditMode로 테스트할 수 있고, "Manager가 시작할 때 예외로 알린다"는 정의서 문장도 지켜진다. **단점**: 검증 호출을 빠뜨리면 틀린 표가 그대로 쓰인다. Manager의 시작 코드에서 반드시 부른다.

### ADR-3. 파생 값을 누가 계산해 화면에 주는가 (T3)

**상태: 확정 (ADR-6의 결과)**

- **Context**: 오늘 받을 칸, 체크로 보일 칸 수, 오늘 받았는가는 저장된 두 값과 오늘 날짜로 계산한다(`spec-fixed.md` 2장).
- **Decision**: `AttendanceManager`가 자기 `IDateProvider`로 계산해 읽기 전용으로 내어 준다. 화면은 날짜를 모른다.
- **Alternatives**: 화면이 `IDateProvider`를 직접 부른다 — 날짜 출처가 화면마다 흩어지고, 서버 판정으로 바꿀 때 화면도 함께 고쳐야 한다.
- **Consequences**: 날짜 출처가 한 곳으로 유지되고 `RedDot`과 창이 같은 값을 본다. **단점**: Manager의 읽기용 값이 늘어난다.

### ADR-4. 엔티티가 오늘 날짜를 어떻게 받는가 (T4)

**상태: 확정 (ADR-6의 결과)**

- **Context**: `Attendance`의 규칙은 모두 오늘 날짜가 있어야 판정된다.
- **Decision**: 규칙 메서드의 인자로 오늘 날짜(`DateTime`)를 받는다. 엔티티는 `IDateProvider`를 들지 않는다.
- **Alternatives**: 엔티티가 `IDateProvider`를 들고 있다 — 엔티티가 시계에 묶이고, 테스트마다 가짜 구현을 만들어야 한다.
- **Consequences**: 엔티티가 순수하게 유지되어 테스트는 날짜 값만 넘기면 된다. **후속 수정**: `spec-fixed.md` 9장의 "가짜 `IDateProvider`로 검증"은 "날짜 값을 직접 넘김"으로 읽는다(정의서는 고치지 않는다). **단점**: 호출하는 쪽이 날짜를 빠뜨리지 않고 넘겨야 한다. 한 번의 수령에서 날짜를 두 번 읽지 않도록 Manager가 한 번 읽어 넘긴다.

### ADR-5. 앱 복귀를 누가 감지하고 이벤트를 내는가 (T5)

**상태: 확정**

- **Context**: 앱을 켜 둔 채 자정을 넘기거나 백그라운드에서 돌아오면 `RedDot`과 열린 창이 함께 맞아야 한다(`spec-fixed.md` 5장, 6장).
- **Decision**: `AttendanceManager`가 `OnApplicationFocus`로 앱 복귀를 감지하고, 오늘 날짜로 다시 판정해 "받을 수 있는가"가 달라졌을 때만 변경 이벤트를 한 번 낸다.
- **Alternatives**: 화면(HUD 버튼, 팝업)이 각자 감지한다 — 감지하는 곳이 둘이라 `RedDot`과 창이 다른 때에 바뀌고, 꺼져 있는 창은 감지하지 못한다.
- **Consequences**: 이벤트가 한 곳에서 한 번만 나가 둘이 같은 시점에 갱신된다. **단점**: `OnApplicationFocus`는 `MonoBehaviour` 콜백이라 EditMode 테스트로 확인할 수 없다. Play로 확인한다.

### ADR-6. 전체 구조 — 파일, 폴더, 이름, 씬 배치 (T6)

**상태: 확정**

- **Context**: 재화·업그레이드·계정을 `.claude/rules/outgame.md`의 5계층으로 만들어 왔다. 출석도 같은 모양이어야 받은 코드를 읽고 검수할 수 있다. 구조 세 가지(엔티티형 / 값 객체와 화면 스냅샷형 / 서비스 통합형)를 비교했다.
- **Decision**: **엔티티형**으로 간다. `Attendance` 엔티티가 `ClaimedCount`와 `LastClaimDate`를 들고, 규칙 메서드는 오늘 날짜를 인자로 받는다. 오늘 날짜는 Manager가 `IDateProvider`에 물어 넘긴다.

```
Assets/01_Script/Outgame/Attendance/
  2.UseCase/    ClaimAttendanceUseCase          // CanExecute / Execute
  3.Manager/    AttendanceManager               // SingletonBehaviour<T>. 상태·저장·변경 이벤트·앱 복귀 감지
  4.Domain/     Attendance                      // 엔티티. 규칙은 오늘 날짜를 인자로 받는다
                IReadOnlyAttendance             // 읽기 전용 약속
                IAttendanceRepository           // 저장소 약속
                IDateProvider                   // 오늘 날짜 약속
                DeviceDateProvider              // 기기 시계 구현 (ADR-1)
                AttendanceRewardSpec            // 한 칸의 보상 기획 값
                AttendanceRewardTableSO         // 7칸 보상 표와 검증 (ADR-2)
  5.Repository/ PlayerPrefsAttendanceRepository // 계정별 PlayerPrefs 두 키
Assets/01_Script/UI/Attendance/
                UI_AttendancePopup              // 출석 창
                UI_AttendanceSlot               // 칸 하나
                UI_AttendanceButton             // HUD 버튼과 RedDot
Assets/07_Data/AttendanceRewardTable.asset
Assets/01_Script/Tests/Editor/Attendance/       // EditMode 테스트
```

- 씬 배치: `AttendanceManager`는 `--- Manager ---` 아래에 두고 `DontDestroyOnLoad`를 쓰지 않는다. 출석 창은 `--- UI ---`의 `HUD` 아래에 두어 `HUD`의 Canvas 크기를 그대로 쓰고, 처음에는 꺼 둔다.
- **Alternatives**:
  - 값 객체와 화면 스냅샷형 — 상태를 불변 값 객체로 두고 규칙을 순수 함수로 두는 안이다. Manager 없이 값만 넘겨 테스트할 수 있어 테스트가 가장 쉽다. 그러나 재화·업그레이드와 모양이 달라 받은 코드를 같은 눈으로 검수할 수 없다.
  - 서비스 통합형 — `IAttendanceService` 하나가 판정·수령·저장을 맡고 구현만 바꿔 서버로 옮기는 안이다(`IAuthService`가 선례). 그러나 서버로 바꿀 때는 어느 안이든 수령 유스케이스를 서버 응답을 기다리게 고친다. 서버 전환은 이번 선택의 기준이 아니다.
- **Consequences**: 업그레이드와 같은 모양이라 읽고 검수하기 쉽다. **단점**: 앱 복귀 때 이벤트를 한 번 내는 것은 Manager 안의 동작이라 EditMode 테스트로 확인할 수 없다(ADR-5). Play로 확인한다.

### ADR-7. 프리팹에 켜져 있는 연출을 누가 끄는가 (T7)

**상태: 확정**

- **Context**: `UI_AttendancePopup.prefab`을 읽어 보니 수령 연출이 모두 켜진 채 저장돼 있었다. 루트의 `Confetti`, 칸마다 `Highlight` 아래의 `Sparkle`, `Slot7`의 `FxGlow`·`FxRays`, 그리고 정의서에 없던 `FxSparkle`도 켜져 있었다. 이번에는 연출을 넣지 않기로 했다(`spec-fixed.md` 5장).
- **Decision**: 출석 화면 코드가 시작할 때 끈다. 프리팹 파일은 고치지 않는다. 끄는 대상에 `FxSparkle`을 더한다.
- **Alternatives**: 프리팹에서 꺼 둔다 — 받은 프리팹을 그대로 두는 원칙과 부딪히고, 나중에 연출을 넣을 때 다시 켜야 한다.
- **Consequences**: 프리팹은 받은 그대로 남고, 연출을 넣기로 하면 끄는 코드만 지우면 된다. **단점**: 코드가 꺼 주기 전 한 프레임 동안 보일 수 있다. 창이 처음에는 꺼져 있으므로 실제로는 보이지 않는다.

### ADR-8. 이번 저장 범위 (T8)

**상태: 확정 (정의서 4장을 옮겨 적음)**

- **Context**: `CLAUDE.md`의 범위에는 "게임 서버 저장"이 있지만 이번 출석은 로컬 `PlayerPrefs`로 저장하기로 이미 정했다.
- **Decision**: 이번에는 계정(이메일)별 `PlayerPrefs`로 저장한다. 서버 저장과 서버 날짜 판정은 **별도 작업**이다.
- **Alternatives**: 이번에 서버 저장까지 포함한다 — 아직 게임 서버가 없고, 출석 규칙을 확인하기 전에 통신까지 끼면 확인할 것이 두 배가 된다.
- **Consequences**: 재화·업그레이드와 같은 저장 방식이라 계정 전환이 이미 검증된 모양으로 동작한다. **단점**: 기기 시계를 바꾸면 하루에 여러 번 받을 수 있다. 막지 않기로 한 결정의 결과이며, 서버가 날짜를 판정하게 바꿀 때 풀린다.

## 4. Out of Scope

이번에 만들지 않는 것이다. "있으면 좋겠다"로 더하지 않는다.

| 항목 | 까닭 |
| --- | --- |
| 수령 연출(`Confetti`, `Sparkle`, `FxGlow`, `FxRays`, `FxSparkle`) | ADR-7. 코드가 끈다. |
| 자동 열기 | 정의서 1장. 버튼을 눌렀을 때만 연다. |
| 수령한 뒤 창을 자동으로 닫기 | 수령 결과(체크, 버튼, 메시지)를 그 자리에서 보여 준다. |
| 수령 효과음 | 사운드는 이번 범위가 아니다. |
| 시계 조작 방어 | ADR-8. 막지 않는다. 서버 날짜 판정으로 바꿀 때 풀린다. |
| 서버 저장과 서버 날짜 판정 | ADR-8. 별도 작업이다. |
| 날짜를 옮기는 디버그 도구 | 날짜가 걸린 확인은 기기 날짜를 바꿔 Play로 한다(1장 성공 기준). |
| 빠진 날 표시(「3일 빠졌어요」 같은 안내) | 정의서 2장은 진행만 유지한다. 빠진 날을 세지 않는다. |
| 새 바퀴 시작 안내 화면 | 체크가 비워지는 것으로 충분하다. 초기화를 저장하지도 않는다. |
| 깨진 저장값 안내 화면 | 경고 로그 **한 줄만** 허용한다. 플레이어에게 보이는 안내는 넣지 않는다. |
| 남은 시간 타이머(`Update` 감시) | 정의서 6장. 창을 연 채 자정을 넘기면 화면이 낡을 수 있고, 닫았다 열면 맞는다. |
| 출석 기록 통계(연속 일수, 누적 수령) | 저장 값이 늘어난다. 저장하는 상태는 두 값뿐이다(정의서 2장). |
| 보상 미리보기 툴팁 | 칸의 글에 이미 적힌다. |

## 5. 용어 정의

| 말 | 이름 |
| --- | --- |
| 출석 | Attendance / AttendanceManager |
| 받은 칸 수 | ClaimedCount |
| 마지막 수령 날짜 | LastClaimDate |
| 오늘 받을 칸 | TodayDay |
| 체크로 보일 칸 수 | CheckedCount |
| 출석 보상 표 | AttendanceRewardTableSO |
| 보상 수령 | Claim |
| 골드·젬 | CurrencyType.Gold·Gem |
| 재화 | Currency |
| 오늘 날짜 | IDateProvider.Today |
