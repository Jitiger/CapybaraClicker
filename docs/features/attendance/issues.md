# 출석체크 이슈 분해

`prd.md`를 수직 슬라이스로 나눈 이슈 목록이다. 정의서(`spec-fixed.md`)와 다르면 `prd.md`를 따른다. 범위 밖 항목은 `prd.md` 4장을 따른다.

## 원칙

- 이슈마다 하나의 동작을 정하고, 그 동작에 필요한 계층(Domain, Repository, Manager, UseCase, UI)을 모두 지나간다. 계층 하나만 만드는 이슈는 없다.
- 이슈마다 "이 이슈만 끝내도 화면에서 보여 줄 수 있는 동작"이 있어야 한다. 아래 표의 셋째 열이 그것이다.
- 앞 이슈의 결과를 쓰는 순서로 놓았다. 뒤 이슈는 앞 이슈의 코드와 화면 위에 동작을 더한다.
- 완료 조건은 Given-When-Then으로 적고 두 묶음으로 나눈다.
  - **EditMode 테스트**: `Assets/01_Script/Tests/Editor/Attendance/`의 테스트로 확인한다.
  - **Play로 확인**: EditMode로 확인할 수 없는 것이다. Play에서 직접 확인한다. 날짜가 걸린 확인은 기기 날짜를 바꿔서 한다(날짜를 옮기는 도구는 넣지 않는다).

## 모든 이슈의 공통 완료 조건

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- `4.Domain`이나 테스트를 고친 이슈는 EditMode 테스트가 모두 통과한다. 테스트가 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
- 화면을 건드린 이슈는 세로 화면(1080×2400)에서 배치를 확인한다.
- 코드 규칙(한국어 주석, 이름, `SingletonBehaviour<T>`의 `base.Awake()`)은 `CLAUDE.md`를 따른다.

## 순서 한눈에 보기

| # | 제목 | 이 이슈만 끝내도 화면에서 보여 줄 수 있는 동작 | 쓰는 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 출석 창을 열고 7일 보상 보기 | 출석 버튼으로 창을 열면 7칸의 일차와 보상이 보이고 오늘 받을 칸이 표시된다 | 없음 |
| 2 | 오늘 출석 보상 받기 | 수령 버튼으로 골드가 늘고 칸이 체크되며 재시작해도 유지된다. 계정마다 진행이 따로다 | 1 |
| 3 | 하루씩 이어 받고 7일 한 바퀴 돌기 | 날짜를 바꾸면 다음 칸이 열리고, 7일차를 받은 날에는 7칸이 체크되며 다음 날 새 바퀴가 시작된다 | 2 |
| 4 | HUD `RedDot`과 앱 복귀 갱신 | 받을 수 있을 때만 `RedDot`이 켜지고, 앱으로 돌아오면 `RedDot`과 열린 창이 한 번에 맞게 바뀐다 | 2 |
| 5 | 깨진 저장값을 처음 출석으로 복원 | 저장값이 깨진 계정도 오류 없이 1일차가 오늘 받을 칸인 창이 열린다 | 2 |

## 점검에서 고친 것

- 보상 표 검증은 따로 이슈로 두면 화면에서 보여 줄 것이 Console 오류뿐이라 이슈 1에 합쳤다. 표를 만드는 이슈에서 바로 검증한다.
- 계정별 진행 분리는 저장 키를 만드는 이슈 2의 동작이라 이슈 2로 옮겼다. 깨진 저장값 이슈는 깨짐 복원만 맡는다.
- 이슈 3은 날짜가 바뀌면 다음 칸을 받는 것이 이슈 2의 수령 규칙으로 이미 동작한다는 점을 설명에 밝히고, 이 이슈가 더하는 것(7일차 완료 표시와 새 바퀴)을 분명히 했다.
- 이슈 1의 구현 목록은 계층별로 쓰여 있었지만 하나의 동작을 지나가는 계층을 적은 것이다. 표현을 "지나가는 계층"으로 고쳤다.

---

## 이슈 1. 출석 창을 열고 7일 보상 보기

### 설명

HUD의 출석 버튼(`AttendanceButton`)을 누르면 출석 창(`UI_AttendancePopup`)이 열리고, 7칸의 일차와 보상 글, 오늘 받을 칸이 보이게 한다. 보상 값은 데이터 에셋에서 읽고, 에셋이 잘못되면 시작할 때 이유가 적힌 예외로 알린다. 수령은 이슈 2에서 붙인다. 구조의 뼈대(ADR-6)를 처음 세우는 이슈라 가장 크다.

이 동작이 지나가는 계층:

- `4.Domain`: `Attendance` 엔티티(`ClaimedCount`, `LastClaimDate`, 오늘 날짜를 인자로 받는 읽기 규칙: 받을 수 있는가, 오늘 받을 칸, 체크로 보일 칸 수), `IReadOnlyAttendance`, `IAttendanceRepository`(`Load`), `IDateProvider`, `DeviceDateProvider`(ADR-1), `AttendanceRewardTableSO`(검사 규칙 `Validate` 포함, ADR-2)와 `Assets/07_Data/AttendanceRewardTable.asset`(정의서 3장의 7칸 값)
- `5.Repository`: `PlayerPrefsAttendanceRepository`의 `Load`(키 `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`). 값이 없으면 기본값(0칸, 날짜 없음)이다. 깨진 값 처리는 이슈 5다.
- `3.Manager`: `AttendanceManager`. `Awake`에서 보상 표를 검사해 틀리면 예외를 던지고, 저장소와 `DeviceDateProvider`를 만들며, 읽기용 파생 값과 변경 이벤트를 내어 준다(ADR-3). 로그인한 계정이 없으면 경고를 남기고 `LoginScene`을 연다. `--- Manager ---` 아래에 두고 `DontDestroyOnLoad`는 쓰지 않는다.
- `2.UseCase`: `ClaimAttendanceUseCase.CanExecute`. `Execute`는 이슈 2에서 만든다.
- `UI`: `UI_AttendancePopup`(칸 3상태, 칸 글, 메시지, `ClaimButton` 활성 여부, 연출 끄기, `CloseButton`), HUD 출석 버튼 스크립트(이름은 구현 때 확정). 화면은 `Start`에서 이벤트를 구독하고 `OnDestroy`에서 해제하며(해제 전에 `null` 확인) `Update`에서 값을 읽지 않는다. 창이 열릴 때마다 현재 값으로 다시 맞춘다.

구현 때 확인할 것:

- 칸의 `Day`와 `Amount` 글 자리, `Coin` 자리에 젬 그림을 어떻게 보일지(`03_Sprite/UI/Icon` 사용 여부). 프리팹 구조를 바꿔야 하면 사용자에게 알린다.
- 팝업이 `GameScene`에서 기본으로 켜져 있는지, HUD 버튼이 이미 연결돼 있는지. `CloseButton`의 클릭 연결은 프리팹에서 비어 있으므로 코드가 연결한다.
- 프리팹 루트 `Canvas`가 `m_RenderMode: 2`(World Space)로 저장돼 있다. 씬에서 어떻게 놓여 있는지 확인한다.
- 프리팹의 연출 오브젝트(`Confetti`, `Sparkle`, `FxGlow`, `FxRays`)와 `FxSparkle`을 어떻게 끌지(ADR-7). `Sparkle`은 8개이고 이름이 겹친다. 프리팹 파일은 손으로 고치지 않고 Editor에서 `UI_AttendancePopup`을 붙여 연결한다.
- `Validate`가 틀린 점을 돌려주고 Manager가 예외를 던지는지, `Validate`가 직접 던지는지. 테스트에서 보상 표를 만들 때 필드를 채우는 방법(`UpgradeTests`의 `JsonUtility` 방식 참고).

### 완료 조건 (EditMode 테스트)

- Given 처음 출석하는 상태(0칸, 날짜 없음), When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 받을 칸은 1이며 체크로 보일 칸 수는 0이다.
- Given 3칸이고 마지막 수령 날짜가 오늘, When 오늘 날짜로 묻는다, Then 받을 수 없고 오늘 받을 칸이 없으며 체크로 보일 칸 수는 3이다.
- Given 3칸이고 마지막 수령 날짜가 어제, When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 받을 칸은 4이며 체크로 보일 칸 수는 3이다.
- Given 마지막 수령 날짜가 오늘이 아닌 날짜(과거와 미래 모두), When 오늘 날짜로 묻는다, Then 받을 수 있다(시계 조작 방어는 넣지 않는다).
- Given 보상 표, When 1일차, 3일차, 7일차의 보상을 읽는다, Then 각각 골드 100, 젬 5, 젬 100이다.
- Given 항목이 7개이고 수량이 모두 0보다 크며 종류가 Gold 또는 Gem인 보상 표, When 검사한다, Then 통과한다.
- Given 항목이 6개 또는 8개인 보상 표, When 검사한다, Then 항목 수가 7이 아니라는 이유로 실패한다.
- Given 수량이 0 또는 음수인 항목이 있는 보상 표, When 검사한다, Then 실패한다.
- Given 종류가 Gold·Gem이 아닌 항목(예: `Count`)이 있는 보상 표, When 검사한다, Then 실패한다.
- Given 보상 표가 연결되지 않았다, When 검사한다, Then 실패한다.

### 완료 조건 (Play로 확인)

- Given 로그인한 새 계정, When `GameScene`에서 출석 버튼을 누른다, Then 출석 창이 열리고 7칸에 `1일차\n+100 골드`부터 `7일차\n+100 젬`까지 보상 표의 글이 보인다(프리팹에 박힌 임시 글이 아니다).
- Given 출석 창이 열린 새 계정, When 칸을 본다, Then 1일차 칸에 `ReadyBg`와 `Highlight`가 켜지고 나머지 6칸은 아무 표시가 없으며 `Check`와 `DoneCover`는 없다.
- Given 출석 창이 열린 새 계정, When 버튼과 메시지를 본다, Then `ClaimButton`이 활성이고 `MessageText`가 「오늘 출석 보상을 받으세요.」다. (수령 누름은 이슈 2에서 연결하므로 이 이슈에서는 누르면 아무 일도 없다.)
- Given 출석 창이 열렸다, When 화면을 본다, Then `Confetti`, `Sparkle`, `FxGlow`, `FxRays`가 보이지 않는다.
- Given 출석 창이 열렸다, When `CloseButton`을 누른다, Then 창이 닫힌다. 닫은 뒤 출석 버튼을 다시 누르면 다시 열린다.
- Given 로그인 없이 `GameScene`을 바로 Play한다, When 시작한다, Then 경고 로그가 남고 `LoginScene`이 열린다.
- Given 로그인 후 `GameScene`이 시작된다, When 창을 열지 않고 그냥 둔다, Then 출석 창은 자동으로 열리지 않는다.
- Given 보상 표 에셋의 항목을 6개로 줄였다, When `GameScene`을 Play한다, Then 시작할 때 Console에 어떤 규칙을 어겼는지 적힌 예외가 난다. 에셋을 정상 값으로 되돌리면 예외 없이 창이 정상으로 열린다.

---

## 이슈 2. 오늘 출석 보상 받기

### 설명

출석 창의 `ClaimButton`을 누르면 오늘 칸의 보상이 지급되고 칸이 체크되며, 같은 날 두 번째 수령은 막힌다. 수령 기록은 계정(이메일)별 `PlayerPrefs`에 저장되어 재시작해도 유지되고, 계정마다 진행이 따로다.

이 동작이 지나가는 계층:

- `4.Domain`: `Attendance`의 수령 규칙(오늘 날짜를 받아 `ClaimedCount`를 `ClaimedCount % 7 + 1`로, `LastClaimDate`를 오늘로 바꾼다. 같은 날 두 번째는 거부한다).
- `5.Repository`: `PlayerPrefsAttendanceRepository`의 `Save`(두 값을 함께 저장하고 `PlayerPrefs.Save()`로 바로 기록한다. 날짜는 `yyyy-MM-dd`, `InvariantCulture`). 키에 이메일이 들어가므로 계정마다 저장이 나뉜다.
- `3.Manager`: 수령 한 번에 날짜를 한 번만 읽고(ADR-4), 엔티티를 바꾸고, 저장하고, 변경 이벤트를 한 번 낸다.
- `2.UseCase`: `ClaimAttendanceUseCase.Execute`. 순서는 `CanExecute` 확인 → 오늘 칸의 보상을 먼저 읽어 둠 → 출석 기록(`AttendanceManager`) → 읽어 둔 보상 지급(`CurrencyManager.Add`)이다. 기록하면 오늘 받을 칸이 바뀌므로 보상은 기록 전에 읽는다.
- `UI`: `ClaimButton` 누름을 `Execute`로 넘기기만 한다. 결과는 변경 이벤트로 받아 체크, 버튼, 메시지가 함께 갱신된다.

### 완료 조건 (EditMode 테스트)

- Given 처음 출석하는 상태, When 오늘 날짜로 수령한다, Then `ClaimedCount`는 1, `LastClaimDate`는 오늘이고 오늘은 더 받을 수 없다.
- Given 오늘 이미 수령한 상태, When 같은 날 다시 수령한다, Then 거부되고 `ClaimedCount`와 `LastClaimDate`는 그대로다.
- Given 이메일 `a@test.com`, When `ClaimedCount` 1과 마지막 수령 날짜 2026-03-05를 저장한다, Then `PlayerPrefs`에 `a@test.com_Attendance_ClaimedCount`(정수 1)와 `a@test.com_Attendance_LastClaimDate`(`2026-03-05`) 키가 생긴다.
- Given 위처럼 저장했다, When 같은 이메일로 불러온다, Then 같은 값이 돌아온다.
- Given 현재 문화권을 날짜 형식이 다른 문화권(예: `ar-SA`)으로 바꿨다, When 저장하고 불러온다, Then 날짜가 같은 `yyyy-MM-dd` 문자열로 저장되고 같은 날짜로 돌아온다.
- Given 이메일 A로 3칸을 저장했다, When 이메일 B로 불러온다, Then B는 0칸과 날짜 없음이다. A로 불러오면 3칸이다.
- Given 3칸을 받은 상태, When 수령 전에 오늘 받을 칸의 보상을 읽는다, Then 4일차 칸의 보상이다. (유스케이스의 순서 자체는 싱글톤 Manager를 직접 부르므로 EditMode로 확인할 수 없고, 이슈 3의 Play로 확인한다.)

### 완료 조건 (Play로 확인)

- Given 골드 0인 로그인한 새 계정과 열린 출석 창, When `ClaimButton`을 누른다, Then HUD 골드가 100이 된다.
- Given 위 수령 직후, When 창을 본다, Then 1일차 칸에 `Check`와 `DoneCover`가 켜지고 `ReadyBg`와 `Highlight`는 꺼진다. 2일차 칸은 아무 표시가 없다. `ClaimButton`은 비활성이고 `MessageText`는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- Given 위 수령 직후, When 창을 닫지 않고 본다, Then 체크, 버튼, 메시지가 수령 즉시 함께 바뀌어 있다.
- Given 오늘 수령을 마쳤다, When 비활성인 `ClaimButton`을 누르려 한다, Then 눌리지 않고 골드는 늘지 않는다.
- Given 오늘 수령을 마쳤다, When Play를 멈췄다가 같은 계정으로 다시 시작해 창을 연다, Then 1일차 체크와 비활성 버튼이 유지되고 골드도 100 그대로다.
- Given 수령 순간, When 화면을 본다, Then 수령 연출(`Confetti` 등)은 나타나지 않는다.
- Given 계정 A로 수령을 마쳤다, When Play를 다시 시작해 다른 계정 B로 로그인해 출석 창을 연다, Then B는 처음 출석(1일차가 오늘 받을 칸, 버튼 활성)이다. 다시 A로 로그인하면 A의 1일차 체크가 유지돼 있다.

---

## 이슈 3. 하루씩 이어 받고 7일 한 바퀴 돌기

### 설명

날짜가 바뀌면 다음 칸을 받을 수 있고, 하루를 걸러도 진행이 유지되며, 7일차를 받은 날에는 7칸이 모두 체크로 보이고 다음 날부터 1일차의 새 바퀴가 시작된다.

이슈 2의 수령 규칙(`ClaimedCount % 7 + 1`, 마지막 수령 날짜가 오늘이 아니면 받을 수 있음)이 이미 있으므로, 날짜가 바뀌면 다음 칸을 받는 것은 그 규칙으로 동작한다. 이 이슈가 코드로 더하는 것은 7일차 완료와 새 바퀴의 표시다. 이 이슈 전까지는 7일차를 받은 다음 날에도 7칸이 그대로 체크로 보인다. 나머지 완료 조건은 이슈 2에서 확인하지 못한 여러 날에 걸친 동작(거른 날, 자정 경계, 보상 순서)을 화면에서 처음 확인하는 것이다.

이 동작이 지나가는 계층:

- `4.Domain`: `Attendance`의 체크로 보일 칸 수 규칙 완성(7칸이고 오늘 받지 않았으면 0, 새 바퀴). 날짜 경계는 시각을 무시하고 날짜만 비교한다.
- `3.Manager`와 `UI`: 새 바퀴의 체크 비움이 변경 이벤트와 창이 열릴 때마다 다시 맞추는 동작으로 화면에 나온다. 초기화를 저장하지 않는다.

### 완료 조건 (EditMode 테스트)

- Given 1칸을 어제 받은 상태, When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 받을 칸은 2이며, 수령하면 `ClaimedCount`가 2다.
- Given 2칸을 사흘 전에 받은 상태(하루 이상 거름), When 오늘 날짜로 묻는다, Then 받을 수 있고 오늘 받을 칸은 3이다. 1일차로 돌아가지 않는다.
- Given 어느 날 00:00에 수령했다, When 그날 23:59:59로 묻는다, Then 받을 수 없다. 다음 날 00:00:00으로 물으면 받을 수 있다. (자정 직전과 직후의 날짜 경계)
- Given 6칸을 어제 받은 상태, When 오늘 수령한다, Then `ClaimedCount`는 7이고 체크로 보일 칸 수는 7이며 오늘은 더 받을 수 없다.
- Given 7칸을 오늘 받은 상태, When 오늘 날짜로 묻는다, Then 체크로 보일 칸 수는 7이고 받을 수 없으며 오늘 받을 칸이 없다.
- Given 7칸을 어제 받은 상태, When 오늘 날짜로 묻는다, Then 체크로 보일 칸 수는 0이고 오늘 받을 칸은 1이며 받을 수 있다. 수령하면 `ClaimedCount`가 1이다.
- Given 2칸을 받은 상태, When 수령 전에 오늘 받을 칸의 보상을 읽는다, Then 3일차 보상(젬 5)이다. 오늘 수령한 뒤에는 오늘 받을 칸이 없고, 다음 날에는 4일차(골드 100)다.

### 완료 조건 (Play로 확인)

기기 날짜를 바꿔 가며 확인한다. 날짜를 바꾼 뒤에는 창을 닫았다가 다시 연다.

- Given 오늘 1일차를 수령했다, When 기기 날짜를 하루 뒤로 바꾸고 창을 닫았다 다시 연다, Then 1일차 칸은 체크로 남고 2일차 칸에 `ReadyBg`와 `Highlight`가 켜지며 `ClaimButton`이 활성이고 메시지는 기본 문구다.
- Given 위 상태, When 수령한다, Then 골드가 100 늘고 2일차 칸이 체크된다.
- Given 2칸을 받은 상태, When 기기 날짜를 이틀 뒤(하루 거름)로 바꾸고 수령한다, Then 3일차 칸이 열리고 젬이 5 늘어난다. 4일차 보상(골드 100)이 지급되지 않는다. (유스케이스의 "보상을 기록 전에 읽는다" 순서를 확인한다.)
- Given 6칸을 받은 상태, When 다음 날 7일차를 수령한다, Then 젬이 100 늘고 7칸이 모두 체크로 보이며 버튼이 비활성이고 메시지는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- Given 7일차를 받은 날, When 기기 날짜를 하루 뒤로 바꾸고 창을 열었다 닫았다 한다, Then 체크가 모두 비워져 1일차 칸이 오늘 받을 칸이 된다. 수령하면 1일차 보상(골드 100)이 지급되고 1일차만 체크된다.
- Given 수령을 마친 상태, When 기기 날짜를 과거로 돌리고 창을 연다, Then 받을 수 있는 상태가 된다(시계 조작은 막지 않는다).
- Given 7일차를 받은 날과 그다음 날의 창, When 세로 화면(1080×2400)에서 본다, Then 7칸 체크와 비운 상태 모두 배치가 어긋나지 않는다.

---

## 이슈 4. HUD `RedDot`과 앱 복귀 갱신

### 설명

HUD 출석 버튼의 `RedDot`이 오늘 받을 수 있을 때만 켜지고, 받으면 꺼진다. 앱을 켜 둔 채 자정을 넘기거나 백그라운드에서 돌아왔을 때도 맞도록, `AttendanceManager`가 `OnApplicationFocus`로 앱 복귀를 감지해 받을 수 있는 상태가 달라졌을 때만 변경 이벤트를 한 번 낸다(ADR-5). 이 이벤트로 `RedDot`과 열려 있는 창이 함께 갱신된다.

이 동작이 지나가는 계층:

- `3.Manager`: 이전의 "받을 수 있는가" 상태를 기억하고, 앱 복귀 때 오늘 날짜로 다시 판정해 달라졌을 때만 이벤트를 낸다.
- `UI`: HUD 버튼 스크립트가 `RedDot`을 켜고 끈다(이벤트 구독은 `Start`, 해제는 `OnDestroy`에서 `null` 확인 후). 시작할 때 현재 값으로 한 번 맞춘다. 열려 있는 출석 창도 같은 이벤트로 갱신된다.

### 완료 조건 (EditMode 테스트)

이 이슈에는 EditMode로 확인할 새 규칙이 없다. "받을 수 있는가"를 날짜별로 판정하는 규칙은 이슈 1과 3의 테스트가 다루고, 앱 복귀 감지와 이벤트는 MonoBehaviour 안의 동작이라 아래 Play로 확인한다(ADR-5, ADR-6).

### 완료 조건 (Play로 확인)

기기 날짜는 시스템 시계를 바꿔서 확인한다. 날짜를 옮기는 도구는 넣지 않는다.

- Given 오늘 아직 수령하지 않은 계정, When `GameScene`이 시작된다, Then HUD 출석 버튼에 `RedDot`이 켜져 있다.
- Given `RedDot`이 켜져 있다, When 출석 창에서 수령한다, Then `RedDot`이 꺼진다.
- Given 오늘 수령을 마쳐 `RedDot`이 꺼져 있다, When 기기 날짜를 다음 날로 바꾸고 앱 창에서 다른 창으로 갔다가 돌아온다, Then `RedDot`이 한 번 켜진다(깜박이거나 두 번 갱신되지 않는다).
- Given 출석 창이 열려 있고 오늘 수령을 마친 상태, When 기기 날짜를 다음 날로 바꾸고 앱 포커스를 잃었다가 돌아온다, Then 열려 있는 창이 `RedDot`과 같은 시점에 갱신되어 새 오늘 받을 칸이 켜지고 `ClaimButton`이 활성이며 메시지가 기본 문구가 된다.
- Given 같은 날, When 앱 포커스를 잃었다가 돌아온다, Then `RedDot`과 창에 아무 변화가 없다(불필요한 갱신이 없다).
- Given Play를 시작한다, When 시작 때나 에디터에서 Game 뷰의 포커스가 바뀐다, Then 불필요한 갱신이나 오류가 나지 않는다.
- Given 출석 창을 연 채 앱이 계속 앞에 있고 그 사이 날짜가 바뀌었다, When 화면을 본다, Then 화면이 갱신되지 않아도 된다(허용된 한계). 이때 `ClaimButton`을 누르면 오늘 날짜로 다시 판정해 받을 수 있으면 수령되고 이미 받았으면 막힌다.
- Given 날짜가 바뀐 뒤 창을 닫았다 다시 연다, When 창이 열린다, Then 현재 값으로 맞는다.
- Given 세로 화면(1080×2400), When HUD를 본다, Then `RedDot`이 출석 버튼 위에서 잘리거나 겹치지 않는다.

---

## 이슈 5. 깨진 저장값을 처음 출석으로 복원

### 설명

저장값이 깨졌어도 예외 없이 처음 출석(0칸, 날짜 없음)으로 돌아가 창이 정상으로 열린다. 깨짐이 있으면 기본값으로 돌린 곳에서 경고 로그 한 줄만 남기고 안내 화면은 넣지 않는다. 이 이슈가 없으면 깨진 값이 그대로 화면의 칸 표시와 수령 규칙에 흘러든다.

깨짐의 기준(정의서 4장): `ClaimedCount`가 0~7 밖이거나, 날짜를 읽지 못하거나, "0칸 ⇔ 날짜 없음"을 어기는 조합(0칸인데 날짜가 있음, 1칸 이상인데 날짜가 없음)이다. 두 값 중 하나라도 깨졌으면 둘 다 기본값으로 돌려 어긋난 상태를 만들지 않는다. 값이 아예 없는 첫 실행은 깨짐이 아니므로 경고를 남기지 않는다.

이 동작이 지나가는 계층:

- `5.Repository`: `Load`의 깨짐 판정과 기본값 복원, 경고 로그.
- `3.Manager`와 `UI`: 복원된 기본값으로 창이 열리고 이후 수령이 정상으로 저장된다.

구현 때 정할 것: 경고를 남기는 클래스와 깨짐 검사 규칙의 위치(저장소와 엔티티 생성 검사에 걸치지 않고 한 곳에서 정해지도록 한다. ADR-6). 경고를 저장소에서 남기면 EditMode로 확인하고, Manager에서 남기면 Play로 확인한다.

### 완료 조건 (EditMode 테스트)

- Given 저장된 값이 없다, When 불러온다, Then 예외 없이 0칸과 날짜 없음이 돌아오고 경고는 남지 않는다.
- Given `ClaimedCount`가 8 또는 -1이다, When 불러온다, Then 0칸과 날짜 없음으로 돌아오고 경고가 한 줄 남는다.
- Given 날짜 문자열을 읽을 수 없다(예: `not-a-date`), When 불러온다, Then 0칸과 날짜 없음으로 돌아온다.
- Given 0칸인데 날짜가 있다, When 불러온다, Then 0칸과 날짜 없음으로 돌아온다.
- Given 1칸 이상인데 날짜가 없다, When 불러온다, Then 0칸과 날짜 없음으로 돌아온다.
- Given 두 값 중 하나만 깨졌다(예: 정상 칸 수와 깨진 날짜), When 불러온다, Then 두 값 모두 기본값이다(어긋난 상태가 없다).
- Given 7칸과 정상 날짜가 저장돼 있다, When 불러온다, Then 정상 흐름이므로 그대로 돌아온다(7 다음은 1이라 0으로 돌아가지 않는다).

### 완료 조건 (Play로 확인)

- Given `PlayerPrefs`의 출석 값을 깨뜨린 계정(예: `ClaimedCount`를 9로), When `GameScene`에서 출석 창을 연다, Then 1일차가 오늘 받을 칸인 처음 출석 상태로 보이고 Console에 경고가 한 줄 남으며 안내 화면은 뜨지 않는다.
- Given 깨진 값으로 시작한 계정, When 1일차를 수령한다, Then 정상 값으로 저장되어 재시작해도 1일차 체크가 유지되고 경고는 더 이상 나지 않는다.
- Given 깨진 값으로 시작한 계정, When HUD를 본다, Then `RedDot`도 처음 출석 상태에 맞게 켜져 있다.
