# 룰렛 태스크 목록

규칙과 화면의 근거는 `spec-fixed.md`, 구조 결정은 `adr.md`다. 이 문서는 구현 순서대로 번호를 매긴 수직 슬라이스 태스크 3개다. 정의서와 ADR의 내용은 이 문서에 맞춰 바꾸지 않았고, 이 문서는 구현을 시작하지 않은 채 만든 계획이다.

## 원칙

- 태스크마다 Play에서 눈으로 확인할 수 있는 동작 하나를 만들고, 그 동작이 지나가는 계층(UI, UseCase, Manager, Domain, Repository)을 모두 지난다. 계층 하나만 만드는 태스크는 없다.
- 번호는 만드는 순서다. 앞 태스크의 결과를 뒤 태스크가 쓴다.
- 완료 조건은 **EditMode 테스트**와 **Play 확인**으로 나눈다. 싱글톤 Manager, UseCase, `OnApplicationFocus`, DOTween 회전, 프리팹 표시는 EditMode로 확인할 수 없으므로 Play로 확인한다(`adr.md`의 「정의서와 다른 곳」).
- 시간과 날짜가 걸린 동작은 기기 시계를 바꿔서 Play로 확인한다. 시계를 옮기는 디버그 도구는 만들지 않는다.
- `spec-fixed.md` 5장의 [미결] 4곳은 사용자가 「추천대로」라고 정했다(`adr.md`의 「미결 4곳의 확정」). 기본 문구는 「룰렛을 돌려 젬을 받으세요.」, 돌리는 중 문구는 이전 문구 유지, 회전 중 `CloseButton`은 비활성, 마지막 횟수를 쓴 돌림의 문구는 「오늘 횟수를 모두 썼어요. 내일 또 오세요!」다. 같은 내용이 `spec-fixed.md` 5장에도 반영돼 있다.

## 모든 태스크의 공통 완료 조건

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- `4.Domain`이나 테스트를 고쳤다면 EditMode 테스트가 모두 통과한다. 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
- 화면을 건드렸다면 세로 화면(1080×2400)에서 확인한다.
- 코드 규칙은 `CLAUDE.md`를 따른다(한국어 주석, `_camelCase` 필드, `[SerializeField] private`).
- 씬과 프리팹은 Editor에서 고친다. 제공 프리팹과 자식 이름을 그대로 쓰고 코드로 UI를 만들지 않는다.

## 순서 한눈에 보기

| # | 제목 | 이 태스크만 끝내도 화면에서 보여 줄 수 있는 동작 | 쓰는 앞 태스크 |
| --- | --- | --- | --- |
| 1 | 룰렛 버튼을 눌러 창을 열면 6칸 보상과 남은 횟수가 보인다 | HUD 상단 오른쪽 버튼 → 창이 열리고 6칸의 젬 개수와 「남은 횟수: 3/3」, `RedDot` | 없음 |
| 2 | 돌리기를 누르면 횟수가 줄고 젬이 들어온다 | `SpinButton` → 젬 잔액 증가, 남은 횟수 감소, 횟수를 다 쓰면 버튼 비활성, 다시 켜도 유지, 날짜가 바뀌면 복구 | 1 |
| 3 | 돌리면 `Wheel`이 당첨 칸에 멈춘다 | `SpinButton` → `Wheel`이 약 3초 돌고 당첨 칸이 `Pin` 아래에서 멈춘 뒤 결과 문구 | 1, 2 |

---

## 태스크 1. 룰렛 버튼을 눌러 창을 열면 6칸 보상과 남은 횟수가 보인다

### 설명

HUD 상단 오른쪽의 `UI_RouletteButton`을 누르면 `UI_RoulettePopup`이 열리고, 데이터 에셋에서 읽은 6칸의 젬 개수와 오늘 남은 횟수가 보인다. 이 태스크에서는 `SpinButton`을 눌러도 아무 일도 일어나지 않는다(태스크 2에서 연결한다).

이 동작이 지나가는 계층:
- **Domain**: `Roulette`(상태 둘과 읽기 규칙), `IReadOnlyRoulette`, `IRouletteRepository`, `RouletteSlot`, `RouletteRewardTableSO`와 `Validate`.
- **Repository**: `PlayerPrefsRouletteRepository.Load`(키 `{이메일}_Roulette_UsedCount`, `{이메일}_Roulette_LastSpinDate`, 깨진 값의 기본값 복원).
- **Manager**: `RouletteManager`가 `OnAwake`에서 표를 검증하고 저장소를 만들어 불러온다. `RemainingCount`, `DailySpinCount`, `CanSpin`, `GetSlot`을 읽기 전용으로 내어 주고 변경 이벤트를 선언한다(ADR-2, 3, 9).
- **UI**: `UI_RouletteButton`(창 열기, `RedDot`), `UI_RoulettePopup`(`Amount0`~`Amount5`, `RemainingText`, `CloseButton`).

구현 때 확인할 것:
- `Assets/07_Data/RouletteRewardTable.asset`을 만든다(칸 6개: 젬 1·2·3·5·10·30, 가중치 35·30·20·10·4·1, 하루 횟수 3).
- `UI_RouletteButton`이 `HUD`나 `GameScene`에 아직 없다. `HUD` 상단 오른쪽에 둘 자리와 앵커를 정하고 팝업과 이어 준다. `RouletteManager`는 `--- Manager ---` 아래에 둔다.
- `UI_RoulettePopup`이 `GameScene`에서 기본으로 켜져 있는지 확인한다(켜져 있으면 처음에 보이지 않게 한다).
- `CLAUDE.md`의 「범위」에서 룰렛을 「만드는 것」으로 옮기는 일은 사용자가 정한 뒤에 한다.
- 프리팹의 임시 글(`Amount0`~`Amount5`, `RemainingText`)은 코드가 덮어쓴다(ADR-10).

### 완료 조건 (EditMode 테스트)

보상 표 검증 (`RouletteRewardTableSO.Validate`)
- Given 칸 6개(젬 1·2·3·5·10·30, 가중치 35·30·20·10·4·1)와 하루 횟수 3, When `Validate`, Then 빈 목록을 돌려준다.
- Given 칸이 5개인 표, When `Validate`, Then 칸 수가 6이어야 한다는 문제가 들어 있다.
- Given 한 칸의 개수가 0인 표, When `Validate`, Then 그 칸의 개수 문제가 들어 있다.
- Given 한 칸의 가중치가 0인 표, When `Validate`, Then 그 칸의 가중치 문제가 들어 있다.
- Given 한 칸의 종류가 Gold·Gem이 아닌 표, When `Validate`, Then 그 칸의 종류 문제가 들어 있다.
- Given 하루 횟수가 0인 표, When `Validate`, Then 하루 횟수 문제가 들어 있다.
- Given 표가 `null`, When `Validate`, Then 표가 연결되지 않았다는 문제가 들어 있다.
- Given 칸의 개수 5와 종류 Gem, When `RouletteSlot`을 `Currency`로 바꾸면, Then 젬 5가 된다.

오늘 쓴 횟수와 남은 횟수 (`Roulette`)
- Given 처음 상태(`new Roulette()`), When 오늘 날짜와 하루 횟수 3으로 `GetRemainingCount`와 `CanSpin`을 묻는다, Then 3이고 `true`다.
- Given 어제 날짜에 3번 쓴 상태, When 오늘 기준으로 `GetUsedCount`와 `GetRemainingCount`(하루 횟수 3), Then 오늘 쓴 횟수는 0이고 남은 횟수는 3이다.
- Given 오늘 날짜에 2번 쓴 상태, When 오늘 기준으로 `GetRemainingCount`(하루 횟수 3), Then 1이고 `CanSpin`은 `true`다.
- Given 오늘 날짜에 3번 쓴 상태, When `GetRemainingCount`와 `CanSpin`, Then 0이고 `false`다.
- Given 오늘 날짜에 5번 쓴 상태(하루 횟수를 줄인 뒤), When `GetRemainingCount`(하루 횟수 3), Then 0이다(음수가 아니다).
- Given 23:59:59와 다음 날 00:00:00, When 어제 쓴 상태로 각각 `GetUsedCount`, Then 23:59:59는 같은 날로 3, 00:00:00은 다음 날로 0이다.
- Given `usedCount`가 -1, When `Roulette`를 만든다, Then 예외가 난다.
- Given `usedCount`가 1 이상인데 날짜가 없음, When `Roulette`를 만든다, Then 예외가 난다.
- Given `usedCount`가 0인데 날짜가 있음, When `Roulette`를 만든다, Then 예외가 난다.

불러오기 (`PlayerPrefsRouletteRepository.Load`)
- Given 저장값이 없다, When `Load`, Then 0회와 날짜 없음이다.
- Given `UsedCount`가 -1로 저장돼 있다, When `Load`, Then 둘 다 기본값(0회, 날짜 없음)이다.
- Given 날짜 문자열을 읽을 수 없다, When `Load`, Then 둘 다 기본값이다.
- Given 횟수 2에 날짜 없음, When `Load`, Then 둘 다 기본값이다.
- Given 횟수 0에 날짜 있음, When `Load`, Then 둘 다 기본값이다.
- Given 이메일 a와 b의 저장값이 각각 다르다, When 각각 `Load`, Then 서로 다른 값을 돌려준다(키가 이메일마다 따로다).

### 완료 조건 (Play로 확인)

- Given 로그인한 계정으로 `GameScene`을 시작했고 저장값이 없다, When HUD 상단 오른쪽 `UI_RouletteButton`을 누른다, Then `UI_RoulettePopup`이 열리고 `Amount0`~`Amount5`에 1·2·3·5·10·30이 보이고 `RemainingText`가 「남은 횟수: 3/3」이고 `MessageText`가 「룰렛을 돌려 젬을 받으세요.」이고 `SpinButton`이 활성이다.
- Given 저장값이 없다, When 창을 열지 않고 HUD를 본다, Then `UI_RouletteButton`의 `RedDot`이 켜져 있다.
- Given 창이 열려 있다, When `CloseButton`을 누른다, Then 창이 닫히고, 다시 버튼을 누르면 같은 값으로 열린다.
- Given 창이 열려 있다, When `SpinButton`을 누른다, Then 아무 일도 일어나지 않는다(이 태스크의 범위 밖).
- Given `RouletteRewardTable.asset`의 한 칸 개수를 바꾼다(예: 5번 칸을 50으로), When Play를 시작해 창을 연다, Then 그 칸의 글이 50이다(프리팹의 임시 글이 아니라 에셋 값이다). 확인한 뒤 값을 되돌린다.
- Given `RouletteRewardTable.asset`의 칸을 5개로 줄인다, When Play를 시작한다, Then Console에 표 검증 오류가 나고 시작이 멈춘다. 확인한 뒤 되돌린다.
- Given 로그인하지 않고 `GameScene`을 바로 시작했다, When Play, Then Console에 경고가 나고 `LoginScene`이 열린다.
- Given 열린 창, When 세로 화면(1080×2400)에서 본다, Then `Wheel`, `Pin`, `SpinButton`, `RemainingText`, `MessageText`가 잘리거나 겹치지 않고, 글꼴은 `Assets/06_Font`의 에셋이다.

---

## 태스크 2. 돌리기를 누르면 횟수가 줄고 젬이 들어온다

### 설명

`SpinButton`을 누르면 가중치로 당첨 칸이 정해지고, 횟수가 줄고 저장되며, 그 칸의 젬이 `CurrencyManager`에 더해진다. 결과 문구는 바로 바뀐다. 횟수를 다 쓰면 `SpinButton`이 비활성이 되고 `RedDot`이 꺼진다. 날짜가 바뀌면 횟수가 돌아온다. 아직 `Wheel`은 돌지 않는다(태스크 3).

이 태스크가 더하는 코드(태스크 1에서 이미 되는 것은 읽기뿐이다):
- **Domain**: `Roulette.TrySpin`, `RouletteRewardTableSO.TotalWeight`와 `PickSlotIndex(double roll)`.
- **Repository**: `PlayerPrefsRouletteRepository.Save`와 `PlayerPrefs.Save()`.
- **Manager**: `RouletteManager.PickSlotIndex()`(`System.Random`), `TrySpin()`(기록·저장·이벤트), `OnApplicationFocus`로 남은 횟수가 달라졌을 때 이벤트 한 번(ADR-5, 6).
- **UseCase**: `SpinRouletteUseCase.CanExecute`와 `Execute(out int slotIndex)`. 순서는 당첨 칸 뽑기 → 보상 읽기 → 기록·저장 → `CurrencyManager.Add`(ADR-8).
- **UI**: `UI_RoulettePopup`의 `SpinButton` 연결과 상태별 표시(`RemainingText`, `MessageText`, 버튼 활성), `UI_RouletteButton`의 `RedDot` 갱신, 창이 열릴 때마다 다시 맞춤.

구현 때 확인할 것:
- 문구는 정의서 5장의 상태별 표와 `adr.md`의 「미결 4곳의 확정」을 따른다(기본 문구 「룰렛을 돌려 젬을 받으세요.」, 마지막 횟수 문구 「오늘 횟수를 모두 썼어요. 내일 또 오세요!」).
- 변경 이벤트는 `Execute` 안에서 난다(ADR-8). 이 태스크에서는 연출이 없으므로 이벤트가 오면 바로 결과 문구를 보여 준다.

### 완료 조건 (EditMode 테스트)

돌리기 (`Roulette.TrySpin`)
- Given 처음 상태, When 오늘 날짜와 하루 횟수 3으로 `TrySpin`, Then `true`이고 남은 횟수가 2이고 `UsedCount`가 1이고 `LastSpinDate`가 오늘이다.
- Given 오늘 2번 쓴 상태, When `TrySpin`, Then `true`이고 남은 횟수가 0이다.
- Given 오늘 3번 쓴 상태, When `TrySpin`, Then `false`이고 `UsedCount`가 그대로 3이다.
- Given 어제 3번 쓴 상태, When 오늘 `TrySpin`, Then `true`이고 `UsedCount`가 1이고 `LastSpinDate`가 오늘이고 남은 횟수가 2다.
- Given 어제 날짜(23:59:59)에 돌린 상태, When 다음 날 00:00:00에 `TrySpin`, Then 새 하루로 보아 `UsedCount`가 1이다.
- Given 오늘 5번 쓴 상태(하루 횟수를 3으로 줄인 뒤), When `TrySpin`, Then `false`다.

당첨 칸 뽑기 (`RouletteRewardTableSO.PickSlotIndex`, 가중치 35·30·20·10·4·1, 합 100)
- Given 표, When `TotalWeight`, Then 100이다.
- Given `roll`이 0, When `PickSlotIndex`, Then 0번 칸이다.
- Given `roll`이 34.999, When `PickSlotIndex`, Then 0번 칸이다.
- Given `roll`이 35, When `PickSlotIndex`, Then 1번 칸이다(칸 경계).
- Given `roll`이 65와 85와 95, When 각각 `PickSlotIndex`, Then 각각 2번, 3번, 4번 칸이다.
- Given `roll`이 99.999, When `PickSlotIndex`, Then 5번 칸이다.
- Given `roll`이 -0.001이거나 100, When `PickSlotIndex`, Then `ArgumentOutOfRangeException`이다.
- Given 가중치가 1·1·1·1·1·1(합 6)인 표와 `roll` 3.5, When `PickSlotIndex`, Then 3번 칸이다(합이 100이 아니어도 구간이 맞는다).

저장 (`PlayerPrefsRouletteRepository.Save`)
- Given 2번 돌린 `Roulette`(날짜 2026-12-09), When `Save` 뒤 새 저장소로 `Load`, Then 횟수 2와 날짜 2026-12-09가 돌아온다.
- Given 같은 상태, When `Save`, Then `PlayerPrefs`에 `{이메일}_Roulette_UsedCount`가 2, `{이메일}_Roulette_LastSpinDate`가 `2026-12-09`로 들어 있다(`InvariantCulture`).
- Given 이메일 a가 저장했다, When 이메일 b로 `Load`, Then b는 기본값이다(계정마다 따로다).

### 완료 조건 (Play로 확인)

- Given 3/3이고 창이 열려 있다, When `SpinButton`을 누른다, Then HUD의 젬이 6칸 중 한 칸의 개수만큼 늘고, `RemainingText`가 「남은 횟수: 2/3」이 되고, `MessageText`가 「+N 젬을 받았어요!」이다(N은 늘어난 젬 개수와 같다). `SpinButton`은 활성이고 `RedDot`은 켜져 있다.
- Given 1번 돌렸다, When 두 번 더 누른다, Then 3번째 뒤에 `RemainingText`가 「남은 횟수: 0/3」이고 `SpinButton`이 비활성이고 `MessageText`가 「오늘 횟수를 모두 썼어요. 내일 또 오세요!」이고 HUD의 `RedDot`이 꺼진다. 총 늘어난 젬이 세 번의 당첨 개수 합과 같다.
- Given 한 번 돌렸다, When Play를 멈췄다 다시 시작한다, Then 창에 「남은 횟수: 2/3」이 보이고 젬 잔액이 유지돼 있다.
- Given 3번 모두 썼다, When 기기 날짜를 하루 뒤로 바꾸고 창을 닫았다 다시 연다, Then 「남은 횟수: 3/3」이고 `SpinButton`이 활성이고 `RedDot`이 켜져 있다.
- Given 3번 모두 썼고 `RedDot`이 꺼져 있다, When 기기 날짜를 하루 뒤로 바꾸고 Unity 창의 포커스를 잃었다 되찾는다(앱 복귀), Then 창을 열지 않아도 `RedDot`이 켜진다. 창이 열려 있었다면 「남은 횟수: 3/3」으로 갱신된다. 같은 날 포커스만 오가면 아무 일도 일어나지 않는다.
- Given 한 번 돌렸다, When 다른 계정으로 로그인해 `GameScene`에 들어간다, Then 그 계정은 「남은 횟수: 3/3」이다.
- Given 횟수를 모두 쓴 상태로 창이 닫혀 있다, When HUD를 본다, Then `RedDot`이 꺼져 있다.
- Given 횟수가 남아 있다, When `SpinButton`을 누른 직후에 창 뒤의 카피바라 쪽을 누른다, Then 창 위 클릭이라 카피바라가 맞지 않는다(기존 규칙이 룰렛 창에서도 지켜진다).

---

## 태스크 3. 돌리면 `Wheel`이 당첨 칸에 멈춘다

### 설명

`SpinButton`을 누르면 이미 정해진 당첨 칸이 `Pin` 아래에 오도록 `Wheel`이 약 3초 동안 돌며 서서히 느려지다 멈춘다. 돌리는 동안에는 버튼이 비활성이고, 멈춘 뒤에 결과 문구와 버튼 상태가 바뀐다.

이 태스크가 더하는 코드(태스크 2는 결과가 바로 보였다):
- **UI**: `UI_RoulettePopup`이 `Execute`가 돌려준 `slotIndex`로 `Wheel`의 목표 각도를 계산해 DOTween으로 돌린다(`SetLink(gameObject)`). `_isSpinning` 표시를 두고 도는 동안 `Refresh`가 `RemainingText`만 바꾸게 한다. 트윈이 끝나면 `_isSpinning`을 풀고 결과 문구와 버튼 상태를 맞춘다. `OnDisable`에서 트윈을 끊고 `Wheel`을 당첨 각도에 맞춘 뒤 `_isSpinning`을 푼다(ADR-7, 8).
- Domain, Manager, UseCase, Repository는 바꾸지 않는다.

구현 때 확인할 것:
- `Wheel` 안에서 칸 6개(`Amount0`~`Amount5`, `GemIcon0`~`GemIcon5`)가 몇 도 간격으로 어느 각도부터 놓여 있는지, `Pin`이 어디를 가리키는지 프리팹에서 확인한 뒤 각도 계산에 쓴다(정의서 11장). `Art`, `Ring`, `Hub`가 `Wheel`과 함께 돌아야 하는지도 본다.
- 회전 중에는 `CloseButton`을 비활성으로 둔다(확정). 그래도 다른 경로로 창이 꺼질 수 있으므로 `OnDisable` 처리는 둔다.

### 완료 조건 (EditMode 테스트)

새로 확인할 규칙이 없다. 이 태스크는 화면 계층(각도 계산, DOTween, `_isSpinning`)만 더하고 Domain 규칙을 바꾸지 않으며, `UI_RoulettePopup`은 EditMode로 확인할 수 없다(ADR-7). 태스크 1, 2의 EditMode 테스트가 모두 통과하는지만 다시 확인한다.

### 완료 조건 (Play로 확인)

- Given 3/3이고 창이 열려 있다, When `SpinButton`을 누른다, Then `Wheel`이 약 3초 돌며 서서히 느려지다 멈추고, 멈춘 칸이 `Pin` 아래에 있다. 그 칸의 `Amount` 글이 HUD 젬 증가량과 `MessageText`의 N과 같다.
- Given 날짜를 바꿔 가며 여러 번 돌린다(6번 이상), When 매번 멈춘 칸을 본다, Then 항상 `Pin` 아래의 칸이 당첨 칸이고, 다른 칸에도 멈춘다(항상 같은 칸이 아니다).
- Given `Wheel`이 도는 중이다, When `SpinButton`을 연타한다, Then 횟수는 한 번만 깎인다. `SpinButton`은 비활성이다.
- Given 돌리는 중이다, When 누른 직후를 본다, Then `RemainingText`는 이미 깎인 값이고 `MessageText`는 이전 문구 그대로다. HUD의 젬은 이미 늘어 있다.
- Given `Wheel`이 멈췄다, When 멈춘 직후를 본다, Then `MessageText`가 「+N 젬을 받았어요!」이고, 남은 횟수가 있으면 `SpinButton`이 다시 활성이다.
- Given 마지막 횟수를 썼다, When `Wheel`이 멈춘다, Then `MessageText`가 「오늘 횟수를 모두 썼어요. 내일 또 오세요!」이고 `SpinButton`이 비활성이다(「+N 젬을 받았어요!」가 아니다).
- Given 한 번 돌려 멈춘 상태, When 다시 돌린다, Then 멈춘 각도에서 이어서 돌고 이번에도 당첨 칸에 멈춘다.
- Given `Wheel`이 도는 중이다, When `CloseButton`을 누르려 한다, Then `CloseButton`이 비활성이라 창이 닫히지 않고, 멈춘 뒤에는 다시 활성이다.
- Given `Wheel`이 도는 중이다, When 다른 경로로 창이 꺼진다(Play 중 Hierarchy에서 `UI_RoulettePopup`을 끈다), Then `Wheel`이 당첨 각도에 맞춰지고 `_isSpinning`이 풀려 다시 열면 `SpinButton`이 횟수에 맞게 활성이다(영구 비활성이 아니다). 젬은 이미 한 번만 지급돼 있고 횟수는 한 번만 깎여 있다.
- Given 돌리는 중이다, When Play를 멈췄다 다시 시작한다, Then 횟수가 깎이고 젬이 들어온 상태가 유지돼 있고 다시 돌릴 수는 없다(횟수가 남아 있다면 남은 만큼만).
- Given 창을 열고 돌리는 동안, When 세로 화면(1080×2400) 캡처를 본다, Then `Wheel`, `Pin`, `SpinButton`, 문구가 잘리거나 겹치지 않는다.

---

## 확인 요청

태스크 목록을 확인해 주세요. 합치거나 쪼개거나 순서를 바꾸려면 알려 주세요.
