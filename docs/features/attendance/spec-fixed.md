# 출석체크 기능 확정 정의서

`spec-original.md`를 바탕으로 질문과 답을 거쳐 확정한 정의서다.
- 1~6장(개요, 규칙, 보상, 저장, 화면, 엣지 케이스)은 확정한 규칙이다. 표시가 없는 항목은 사용자가 직접 정한 것이고, **[추천 확정]**은 사용자가 "남은 것은 추천대로"라고 맡긴 것이다.
- 7장(구조), 9장(테스트), 10장(완료 기준), 11장은 확정이 아니라 **제안 초안**이다. 누가 무엇을 만들고 어느 계층에 둘지는 12장 「기술 결정 TODO」를 PRD와 ADR로 정한 뒤 확정한다.

## 1. 개요

- 하루에 한 번 출석하면 보상을 받는다. 7칸이 한 바퀴이고 바퀴는 반복된다.
- HUD의 출석 버튼(`AttendanceButton`)을 누르면 출석 창(`UI_AttendancePopup`)이 열린다.
- 로그인 직후 자동으로 열지 않는다. 버튼을 눌렀을 때만 연다.

## 2. 출석 규칙

| 항목 | 확정 내용 |
| --- | --- |
| 하루의 기준 | 기기 시계의 날짜. 자정(0시)에 하루가 바뀐다. |
| 시계 조작 | 이번에는 막지 않는다. 나중에 서버가 날짜를 판정하도록 바꾼다. |
| 판정 | 마지막 수령 날짜가 오늘이 아니면 오늘 받을 수 있다. 마지막 수령 날짜가 없으면 받을 수 있다. (과거 날짜인지 따지지 않는다. 시계 조작 방어를 넣지 않기로 한 결정의 결과다.) |
| 빠진 날 | 진행은 유지된다. 하루가 지나면 그다음 칸을 받을 수 있다. 1일차로 돌아가지 않는다. |
| 7일차 이후 | 7일차를 받은 날에는 7칸이 모두 체크로 보인다. 그다음 출석부터 1일차의 새 바퀴가 시작된다. 체크는 수령 순간이 아니라 다음 날 첫 열람 때 비워 보이며, 따로 초기화를 저장하지 않는다. |
| 하루 한 번 | 같은 날 두 번째 수령은 막는다. |

### 상태와 파생 값

저장하는 상태는 두 값뿐이다.

- `ClaimedCount`: 현재 바퀴에서 받은 칸 수. 0~7. 7일차를 받으면 7이다.
- `LastClaimDate`: 마지막 수령 날짜. 시각 없이 날짜만. 없으면 한 번도 안 받은 것이다.

화면과 규칙에 쓰는 값은 여기서 계산한다.

- 오늘 이미 받았는가: `LastClaimDate == 오늘`
- 오늘 받을 칸(1~7): `ClaimedCount % 7 + 1`. 받았으면 오늘 받을 칸은 없다.
- 체크로 보일 칸 수:
  - 오늘 받은 경우: `ClaimedCount` (7일차를 받은 날은 7)
  - 오늘 안 받았고 `ClaimedCount == 7`인 경우: 0 (새 바퀴)
  - 그 밖: `ClaimedCount`
- 수령하면 `ClaimedCount`는 `ClaimedCount % 7 + 1`이 되고 `LastClaimDate`는 오늘이 된다.

## 3. 보상

값은 코드에 두지 않고 `Assets/07_Data/AttendanceRewardTable.asset`(ScriptableObject)에 둔다. `UpgradeSpecTable.asset`과 같은 방식이다.

| 일차 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 골드 100 | 골드 100 | 젬 5 | 골드 100 | 골드 100 | 젬 5 | 젬 100 |

- 7일차만 크게 주는 이유: 7일을 다 채우면 젬 업그레이드를 한 번에 여러 단계 살 수 있게 하려는 기획 의도다.
- 항목은 7개이고 항목마다 `CurrencyType`(Gold 또는 Gem)과 수량을 가진다. 보상은 기존 `Currency` 값 객체로 다룬다.
- 검증 **[추천 확정]**: 시작할 때 `AttendanceManager`가 검사해 항목 수가 7이 아니거나, 수량이 0 이하이거나, 종류가 Gold·Gem이 아니면 예외로 알린다.
- 지급은 `CurrencyManager.Add`로만 한다.

## 4. 저장

- 계정(이메일)마다 `PlayerPrefs`에 저장한다. 다른 재화 저장소와 같은 방식이다.
- 키 **[추천 확정]**: `{이메일}_Attendance_ClaimedCount`(정수), `{이메일}_Attendance_LastClaimDate`(`yyyy-MM-dd`, `InvariantCulture`).
- 불러올 때 값이 없거나 깨졌으면 예외 없이 기본값(0칸, 날짜 없음)으로 돌려준다. 두 값 중 하나라도 깨졌으면 둘 다 기본값으로 돌려, 서로 어긋난 상태를 만들지 않는다.
- 깨짐의 기준 **[추천 확정]**: `ClaimedCount`가 0~7 밖이거나, 날짜를 읽지 못하거나, "0칸 ⇔ 날짜 없음"을 어기는 조합(0칸인데 날짜가 있음, 1칸 이상인데 날짜가 없음)이면 깨진 것이다. 한 번이라도 받으면 `ClaimedCount`는 1~7을 오가고 0으로 돌아가지 않으므로(7 다음은 1) 정상 흐름과 충돌하지 않는다.
- 수령할 때만 저장하고 디스크에 바로 기록한다(`PlayerPrefs.Save()`).
- 서버 저장으로 옮길 때는 저장소 구현만 바꾼다.

## 5. 화면

프리팹(`UI_AttendancePopup`, HUD)은 설정이 끝난 채로 받은 것이다. 코드로 UI를 만들지 않고 프리팹 안의 이름을 그대로 참조한다.

### 칸 3상태 (`Slot1`~`Slot7`)

| 상태 | 표시 |
| --- | --- |
| 받음 | `Check`, `DoneCover`를 켠다. |
| 오늘 받을 칸 | `ReadyBg`, `Highlight`를 켠다. |
| 아직 못 받는 칸 | 아무 표시도 하지 않는다. 오늘 이미 받았다면 다음 칸도 내일까지는 이 상태다. |

### 버튼과 메시지

| 상태 | `ClaimButton` | `MessageText` |
| --- | --- | --- |
| 오늘 받을 수 있음 | 활성 | 기본 문구 「오늘 출석 보상을 받으세요.」 |
| 오늘 이미 받음 | 비활성 | 「오늘 보상을 받았어요. 내일 또 오세요!」 |

- `ClaimButton`의 활성 여부는 UseCase의 `CanExecute`로 정하고, 누름은 `Execute`로 넘기기만 한다.

### HUD `RedDot`

- 오늘 받을 수 있을 때만 켜고, 받으면 끈다.
- 앱을 켜 둔 채 자정을 넘기거나 백그라운드에서 돌아왔을 때도 맞아야 한다. 아래 「갱신 방식」의 앱 복귀 규칙으로 갱신한다.

### 칸의 글

- 칸의 일차와 보상 글은 데이터 에셋에서 읽어 코드로 덮어쓴다. 예: `7일차\n+100 젬`. 큰 숫자는 `ToFormattedString()`으로 적는다.
- 프리팹에 박혀 있는 임시 글(예: 7일차 「+5 젬」)은 확정 값과 다르므로 신뢰하지 않는다. 프리팹 파일을 손으로 고치지 않는다.

### 갱신 방식

- 화면은 `AttendanceManager`의 변경 이벤트를 `Start`에서 구독하고 `OnDestroy`에서 해제한다(해제 전에 `null` 확인). 시작할 때 현재 값으로 한 번 맞추고, `Update`에서 값을 읽지 않는다.
- 출석 창은 열릴 때마다 현재 값으로 다시 맞춘다(닫아 둔 사이 날짜가 바뀌었을 수 있다).
- 앱이 다시 앞으로 돌아올 때 날짜를 다시 판정하고, 받을 수 있는 상태가 달라졌으면 변경 이벤트를 한 번 낸다. 이 이벤트로 `RedDot`과 열려 있는 창이 갱신된다. 누가 이를 감지하고 낼지는 12장 TODO다.
- 수령하면 체크, 버튼, 메시지, `RedDot`이 이벤트 한 번으로 함께 갱신된다.

### 이번에 넣지 않는 것

- 수령 연출(`Confetti`, `Sparkle`, `FxGlow`, `FxRays`)은 켜지 않는다. 프리팹에서 기본으로 켜져 있다면 코드가 꺼 둔다. 필요하면 나중에 별도 요청으로 더한다.
- 자동 열기, 시계 조작 방어, 서버 저장, 빠진 날 표시, 초기화 안내.

## 6. 엣지 케이스 **[추천 확정]**

| 상황 | 처리 |
| --- | --- |
| 출석 창을 닫아 둔 사이 자정을 넘김 | 창이 열릴 때마다 현재 값으로 다시 맞춘다. |
| 앱을 켜 둔 채 자정을 넘기거나 백그라운드에서 돌아옴 | 앱이 앞으로 돌아올 때 날짜를 다시 판정하고, 받을 수 있는 상태가 달라졌으면 변경 이벤트를 한 번 내 `RedDot`과 열린 창을 갱신한다. |
| 출석 창을 연 채 앱이 계속 앞에 있는 상태로 자정을 넘김 | `Update` 감시는 두지 않는다. 화면이 낡을 수 있으며 닫았다 다시 열면 맞는다. 수령을 누르면 `CanExecute`가 오늘 날짜로 다시 판정한다. |
| 수령 도중 앱 종료 | 출석 기록 저장을 먼저, 보상 지급을 나중에 한다(지급할 보상은 기록 전에 읽어 둔 것이다). 중복 지급은 막고, 그 틈새에 끊기면 보상만 잃을 수 있다. 서버가 기록을 판정한 뒤 지급하는 순서와도 같다. |
| 로그인한 계정이 없음 | 다른 Manager와 같이 경고를 남기고 `LoginScene`을 연다. 저장소는 `null`이며 저장하지 않는다. 읽기용으로는 기본 상태(0칸, 날짜 없음)를 든다. |
| 계정이 바뀜 | 이메일마다 키가 달라 출석도 따로 진행된다. `GameScene`이 열릴 때 로그인한 이메일로 불러온다. |
| 기기 시계를 과거로 돌림 | 막지 않는다(`LastClaimDate != 오늘`이면 받을 수 있다). 서버 판정 전환 시 해결한다. |
| 저장값이 깨짐 | 4장의 규칙대로 기본값(처음 출석)으로 돌아간다. |
| 7일차를 받은 날 | 7칸 모두 체크, 버튼 비활성, 「오늘 보상을 받았어요. 내일 또 오세요!」 |

## 7. 구조

`.claude/rules/outgame.md`의 5계층을 따른다.

```
Assets/01_Script/Outgame/Attendance/
  2.UseCase/   ClaimAttendanceUseCase        // CanExecute / Execute. AttendanceManager와 CurrencyManager를 이어 준다.
  3.Manager/   AttendanceManager             // SingletonBehaviour<T>. 상태를 들고 저장하고 변경 이벤트를 한 번 낸다.
  4.Domain/    Attendance                    // 엔티티. 규칙(받을 수 있는가, 수령, 체크 칸 수)을 가진다.
               IReadOnlyAttendance           // 읽기 전용 약속
               IAttendanceRepository         // 저장소 약속
               IDateProvider                 // 오늘 날짜를 알려 주는 약속(서버 판정으로 바꿀 자리)
               AttendanceRewardTableSO       // 7칸 보상 기획 값
  5.Repository/ PlayerPrefsAttendanceRepository
               DeviceDateProvider            // 기기 시계의 날짜 구현
Assets/01_Script/UI/Attendance/
               UI_AttendancePopup            // 팝업 화면
               UI_AttendanceButton (이름은 구현 때 확정) // HUD 버튼과 RedDot
Assets/07_Data/AttendanceRewardTable.asset
Assets/01_Script/Tests/Editor/                // Domain 테스트
```

- 참조 방향은 UI → UseCase → Manager → Domain 이다. 화면은 값 읽기와 이벤트 구독만 Manager를 바로 쓰고, 이때 Domain은 `IReadOnlyAttendance`로만 받는다.
- Manager끼리는 부르지 않는다. 보상 지급과 출석 기록을 엮는 일은 `ClaimAttendanceUseCase`가 한다.
- 수령 순서(UseCase): `CanExecute` 확인 → 오늘 받을 칸의 보상을 먼저 읽어 둠 → 출석 기록(`AttendanceManager`) → 읽어 둔 보상 지급(`CurrencyManager.Add`). 기록하면 `ClaimedCount`가 올라 "오늘 받을 칸"이 바뀌므로, 기록 뒤에 보상을 읽으면 다음 칸의 보상이 지급된다.
- 날짜 판정은 `IDateProvider` 한 곳으로 모은다. 나중에 서버 판정으로 바꿀 때 이 약속의 구현만 갈아 끼운다. Unity 6의 .NET 환경에 `DateOnly`가 없으므로 날짜는 `DateTime`의 날짜 부분으로 다룬다.
- Hierarchy: `AttendanceManager`는 `--- Manager ---` 아래에 둔다(씬이 바뀌면 다시 불러오므로 `DontDestroyOnLoad`는 쓰지 않는다). 팝업은 `--- UI ---` 아래의 기존 배치를 쓰며 씬 파일은 Editor에서 고친다.
- 코드 규칙, 한국어 주석, 용어(`AttendanceManager` 등)는 CLAUDE.md를 따른다.

## 8. 용어

| 말 | 이름 |
| --- | --- |
| 출석 | Attendance / AttendanceManager |
| 받은 칸 수 | ClaimedCount |
| 마지막 수령 날짜 | LastClaimDate |
| 출석 보상 | AttendanceRewardTableSO |
| 보상 수령 | Claim |
| 골드·젬 | CurrencyType.Gold·Gem |
| 재화 | Currency |
| 오늘 날짜 | IDateProvider.Today |

## 9. 테스트 (EditMode, `Assets/01_Script/Tests/Editor`)

`Attendance` 엔티티를 가짜 `IDateProvider`로 검증한다. 테스트가 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.

- 처음 출석: 받을 수 있고 오늘 받을 칸이 1이다.
- 수령 후: 같은 날에는 받을 수 없고, `ClaimedCount`가 1이다.
- 다음 날: 받을 수 있고 오늘 받을 칸이 2이다.
- 하루를 거른 뒤: 진행이 유지되어 그다음 칸이 열린다.
- 7일차를 받은 날: 체크 칸 수 7, 받을 수 없다.
- 7일차 다음 날: 체크 칸 수 0, 오늘 받을 칸 1, 수령하면 `ClaimedCount`가 1이다.
- 자정 직전과 직후의 날짜 경계.
- 보상 표 검증: 항목 수 7이 아님, 수량 0 이하, 종류가 Gold·Gem이 아님.
- 저장 키와 날짜 형식 왕복, 깨진 값의 기본값 복원(범위 밖 숫자, 날짜 파싱 실패, "0칸 ⇔ 날짜 없음"을 어기는 조합).
- 수령할 때 지급되는 보상은 수령 전 오늘 받을 칸의 보상이다(3일차 젬 5 다음에 4일차 골드 100이 지급되지 않는다).
- 앱 복귀 때 날짜가 바뀌어 받을 수 있는 상태가 달라지면 변경 이벤트가 한 번 난다.

## 10. 완료 기준

- 컴파일 오류가 없다(Console 확인).
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- 위 EditMode 테스트가 모두 통과한다.
- 세로 화면(1080×2400)에서 출석 창의 배치와 칸 3상태, 버튼, 메시지, `RedDot`을 확인한다.

## 11. 구현 때 확인할 것

- 칸의 `Day`와 `Amount` 글이 각각 무엇을 표시하는 자리인지, `Coin` 자리에 젬 그림을 어떻게 보일지(`03_Sprite/UI/Icon`의 스프라이트 사용 여부)를 프리팹과 에셋에서 확인한다. 구조를 바꿔야 하면 사용자에게 알린다.
- 팝업이 `GameScene`에서 기본으로 켜져 있는지, HUD 버튼과 `CloseButton`이 이미 연결돼 있는지 확인한다.

## 12. 기술 결정 TODO

누가 무엇을 만들고 어느 계층에 둘지 같은 구조 결정이다. 이 문서에서는 정하지 않았고, 다음 단계에서 PRD와 ADR로 정한다. 7장 구조는 이 결정이 끝나기 전까지 초안이다. 아래 추천은 PRD와 ADR에서 검토할 출발점일 뿐 확정이 아니다.

| # | 결정할 것 | 문서의 관련 위치 | 선택지 | 추천과 이유 |
| --- | --- | --- | --- | --- |
| T1 | 날짜 공급 구현(`DeviceDateProvider`)을 어느 계층에 두고 누가 만드는가 | 7장 구조, 7장 날짜 판정 | (a) `5.Repository`에 둔다. 그러나 Repository는 저장소 구현이고 Manager가 `Awake`에서 만들 수 있는 것도 자기 도메인의 Repository 구현뿐이라 규칙 문서와 어긋난다. (b) `IDateProvider` 옆 `4.Domain`에 두고 Manager가 `Awake`에서 만든다. (c) 규칙 문서에 예외를 추가한다. | (b). `DateTime.Today`는 순수 .NET 코드라 Domain 조건에 맞고, 규칙 문서를 바꾸지 않아도 된다. 서버 판정으로 바꿀 때는 이 구현만 갈아 끼운다. |
| T2 | 보상 표 검증 규칙(7개, 수량 0 초과, 골드·젬)을 어디에 두는가 | 3장 검증, 9장 테스트 | (a) Manager가 직접 검사한다. EditMode 테스트로 돌리기 어렵다. (b) `AttendanceRewardTableSO`의 `Validate`(Domain)에 규칙을 두고 Manager가 시작할 때 불러 예외를 던진다. | (b). 규칙 문서의 "Manager가 시작할 때 예외로 알린다"를 지키면서 규칙 본체를 테스트할 수 있다. |
| T3 | 파생 값(오늘 받을 칸, 체크 칸 수, 오늘 받았는가)을 누가 계산해 화면에 주는가 | 2장 파생 값, 5장 | (a) 화면이 `IDateProvider`를 직접 부른다. (b) Manager가 자기 `IDateProvider`로 계산해 읽기 전용으로 내어 준다. | (b). 화면이 날짜를 모르면 날짜 출처가 한 곳으로 유지되고, 서버 판정으로 바꿀 때 화면이 바뀌지 않는다. |
| T4 | 엔티티(`Attendance`)가 오늘 날짜를 어떻게 받는가 | 7장 `Attendance`, 9장 테스트 | (a) 엔티티가 `IDateProvider`를 들고 있다. (b) 규칙 메서드의 인자로 오늘 날짜를 받는다. | (b). 엔티티가 시계에 묶이지 않아 순수하게 유지되고, 테스트는 날짜 값만 넘기면 된다. 이 경우 9장의 "가짜 `IDateProvider`"는 "날짜 값을 직접 넘김"으로 바뀐다. |
| T5 | 앱 복귀(포그라운드)를 누가 감지하고 변경 이벤트를 내는가 | 5장 갱신 방식, 6장 | (a) `AttendanceManager`가 `OnApplicationFocus`로 감지해 이벤트를 낸다. (b) 화면(HUD 버튼, 팝업)이 각자 감지한다. | (a). 이벤트가 한 곳에서 한 번만 나가서 `RedDot`과 팝업이 같은 시점에 갱신된다. |
| T6 | 파일, 폴더, 이름 전체 구성과 씬 배치 | 7장 전체 | 7장 초안(`ClaimAttendanceUseCase`, `AttendanceManager`, `Attendance`, `IReadOnlyAttendance`, `IAttendanceRepository`, `IDateProvider`, `AttendanceRewardTableSO`, `PlayerPrefsAttendanceRepository`, `UI_AttendancePopup`, HUD 버튼 스크립트 이름, Manager의 `--- Manager ---` 배치와 `DontDestroyOnLoad` 미사용) | T1~T5를 정한 뒤 이 초안을 확정한다. |
| T7 | 수령 연출 4종(`Confetti`, `Sparkle`, `FxGlow`, `FxRays`)이 프리팹에서 기본으로 켜져 있을 때 누가 끄는가 | 5장 이번에 넣지 않는 것 | (a) 코드가 시작할 때 끈다. (b) 프리팹 쪽에서 처리한다(프리팹은 받은 그대로 두는 원칙과 충돌 가능). | 프리팹 확인 뒤 결정한다. 확인 전에는 (a)를 가정한다. |
| T8 | 범위 확인: CLAUDE.md의 범위에는 "게임 서버 저장"이 있는데 이번 출석은 로컬 `PlayerPrefs`로 저장한다 | 4장, 5장 이번에 넣지 않는 것 | (a) 이번 장은 로컬 저장으로 둔다(서버 판정은 나중). (b) 이번에 서버 저장을 포함한다. | (a). 이미 확정한 결정이다. PRD에 "서버 전환은 별도 작업"으로 적어 두는 것을 추천한다. |
