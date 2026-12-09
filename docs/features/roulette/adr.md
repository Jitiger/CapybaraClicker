# 룰렛 기술 결정 기록 (ADR)

`spec-fixed.md` 12장의 기술 결정 TODO(T1~T11)를 ADR로 정한 문서다. 규칙과 화면의 근거는 `spec-fixed.md`이고, 이 문서는 「어떤 구조로 만들지」만 다룬다. 번호는 TODO 번호와 같다(ADR-1 = T1).

각 ADR은 세 가지를 적는다.

1. **맥락**: 왜 이 결정이 필요한가
2. **결정**: 무엇으로 정했고, 왜 이 구조로 정했는가 (고르지 않은 안과 이유 포함)
3. **장단점**: 이 결정의 장점과 단점(트레이드오프)

- **누가 정했는가**: 사용자가 「어떤 구조로 만들지 ADR로 남겨 줘」라고 요청했고 구조 안은 따로 고르지 않았다. 그래서 `spec-fixed.md`의 추천을 근거로 채웠다. 다른 안을 원하면 해당 ADR을 고친다. 아직 사용자의 검토를 받지 않았다.
- **읽은 근거**: `CLAUDE.md`, `.claude/rules/outgame.md`, `Assets/01_Script/Outgame/Attendance/`(`Attendance`, `AttendanceManager`, `ClaimAttendanceUseCase`, `AttendanceRewardTableSO`, `IDateProvider`, `DeviceDateProvider`)와 `UI/Attendance/`, `CurrencyManager`, `docs/features/attendance/prd.md`의 ADR, `UI_RoulettePopup`·`UI_RouletteButton` 프리팹, `GameScene`.
- `spec-original.md`는 고치지 않았다. `spec-fixed.md`는 [미결] 4곳을 확정한 내용만 사용자의 요청으로 반영했다. 그 밖에 정의서와 다르면 이 문서를 따른다.

## 정의서와 다른 곳

| 항목 | 정의서 | 이 문서 | 근거 |
| --- | --- | --- | --- |
| 당첨 칸 뽑기를 가진 곳 | 7장: `Roulette` 엔티티 | `RouletteRewardTableSO.PickSlotIndex` | ADR-6. 가중치를 가진 쪽이 표다. |
| 앱 복귀 때 이벤트를 내는 조건 | 5장·6장: 「돌릴 수 있는 상태가 달라졌으면」 | 「오늘 남은 횟수가 달라졌으면」 | ADR-5. 1→3처럼 돌릴 수 있는 상태는 같아도 `RemainingText`가 낡는다. |
| 앱 복귀 이벤트와 돌릴 때 지급되는 보상의 확인 | 9장: EditMode 테스트 | Play로 확인한다 | ADR-5, ADR-8. 싱글톤 Manager와 UseCase는 EditMode로 확인할 수 없다(출석과 같다). |
| 하루 횟수를 엔티티가 아는가 | 9장이 「엔티티가 하루 횟수 3을 안다」로 읽힐 수 있다 | 하루 횟수는 데이터 에셋에 있고 규칙 메서드의 인자로 받는다 | ADR-4 |

## 한눈에 보기

| ADR | 결정할 것 | 결정 |
| --- | --- | --- |
| ADR-1 (T1) | 날짜 공급을 어디에 두는가 | 출석의 `IDateProvider`와 `DeviceDateProvider`를 그대로 쓴다. 파일은 옮기지 않는다. |
| ADR-2 (T2) | 보상 표 검증 | `RouletteRewardTableSO.Validate`(Domain). Manager가 `OnAwake`에서 불러 예외로 알린다. |
| ADR-3 (T3) | 파생 값 계산 | `RouletteManager`가 계산해 읽기 전용으로 내어 준다. |
| ADR-4 (T4) | 엔티티가 날짜를 받는 법 | 규칙 메서드의 인자로 오늘 날짜와 하루 횟수를 받는다. |
| ADR-5 (T5) | 앱 복귀 감지 | `RouletteManager.OnApplicationFocus`. 남은 횟수가 달라졌을 때 이벤트 한 번. |
| ADR-6 (T6) | 난수 | `PickSlotIndex(double roll)`이 값을 받는다. Manager가 `System.Random`으로 만든다. |
| ADR-7 (T7) | 회전 연출 | `UI_RoulettePopup`이 DOTween으로 직접 돌린다. |
| ADR-8 (T8) | 돌리기와 연출의 이음 | `SpinRouletteUseCase.Execute`가 당첨 칸 번호를 돌려주고 화면이 그 번호로 연출한다. |
| ADR-9 (T9) | 전체 구조 | 엔티티형(안 A). 출석과 같은 5계층. |
| ADR-10 (T10) | 프리팹 임시 글 | 코드가 시작할 때 덮어쓴다. 프리팹은 고치지 않는다. |
| ADR-11 (T11) | 저장 범위 | 로컬 `PlayerPrefs`. 서버 전환은 별도 작업. |

---

### ADR-1. 날짜 공급을 어느 도메인·계층에 두는가 (T1)

**상태: 확정**

**1. 맥락**

룰렛도 출석처럼 「기기 시계의 날짜」로 하루를 판정한다(`spec-fixed.md` 2장). 그런데 `IDateProvider`와 `DeviceDateProvider`는 지금 `Assets/01_Script/Outgame/Attendance/4.Domain/`에 있다. 같은 일을 하는 코드가 둘이 되지 않게, 룰렛이 이것을 어떻게 쓸지 정해야 한다. `.claude/rules/outgame.md`는 도메인 사이 참조를 금지하지 않는다. 금지하는 것은 아래 계층이 위 계층을 부르는 것과 Manager끼리 서로 부르는 것이다.

**2. 결정**

출석의 `IDateProvider`와 `DeviceDateProvider`를 룰렛이 그대로 쓴다. `RouletteManager`가 `OnAwake`에서 `new DeviceDateProvider()`를 만든다. 파일은 옮기지 않는다.

이유: 한 줄짜리 약속이라 새로 만들 만큼 크지 않고, 서버 날짜 판정으로 바꿀 때 한 곳만 고치면 두 도메인이 함께 바뀐다.

고르지 않은 안:
- 룰렛 폴더에 같은 모양의 약속과 구현을 따로 둔다 — 한 줄짜리가 두 벌이 되고 서버 판정으로 바꿀 때 두 곳을 고쳐야 한다.
- 공용 폴더로 옮긴다 — 날짜를 쓰는 도메인이 둘뿐인데 출석 코드와 테스트를 건드린다. 요청 범위 밖이다.

**3. 장단점**

- 장점: 중복도 이동도 없다. 출석 파일을 건드리지 않는다. 서버 날짜 판정 전환 때 구현 한 곳만 갈아 끼운다.
- 단점: 룰렛의 Domain이 출석 도메인의 파일에 기댄다. 출석 도메인을 지우거나 옮기면 룰렛도 깨진다. 날짜를 쓰는 도메인이 세 번째로 생기면 공용 폴더로 옮기는 것을 그때 다시 정한다. 출석 ADR-1(`DeviceDateProvider`는 `4.Domain`)은 그대로 지킨다.

### ADR-2. 보상 표 검증 규칙을 어디에 두는가 (T2)

**상태: 확정**

**1. 맥락**

표가 틀리면 룰렛이 잘못 돈다. 지켜야 할 규칙은 칸 6개, 개수와 가중치가 0 초과, 종류가 Gold·Gem, 하루 횟수가 1 이상이다(`spec-fixed.md` 3장). 출석은 `AttendanceRewardTableSO.Validate`가 틀린 점을 모아 돌려주고 Manager가 `OnAwake`에서 예외를 던진다.

**2. 결정**

`RouletteRewardTableSO`(`4.Domain`)에 `public static IReadOnlyList<string> Validate(RouletteRewardTableSO table)`를 둔다. `RouletteManager.OnAwake`가 불러 틀린 점이 있으면 `InvalidOperationException`을 던진다. 칸 수는 `Roulette.SlotCount = 6` 상수로 둔다.

이유: 규칙 본체를 Domain에 두면 EditMode로 확인할 수 있다. 출석과 같은 방식이라 읽는 사람이 헷갈리지 않는다.

고르지 않은 안: Manager가 직접 검사한다 — 규칙이 싱글톤 안에 있어 EditMode로 확인할 수 없다.

**3. 장단점**

- 장점: `ScriptableObject.CreateInstance`로 만든 표로 규칙을 EditMode에서 확인한다. 틀린 점을 한 번에 모아 알린다.
- 단점: 표가 틀리면 `OnAwake`에서 멈춰 Play가 시작되지 않는다. 기획 값 실수를 일찍 알리려는 것이다(출석과 같다).

### ADR-3. 파생 값을 누가 계산해 화면에 주는가 (T3)

**상태: 확정 (ADR-9의 결과)**

**1. 맥락**

오늘 쓴 횟수와 남은 횟수는 저장된 `LastSpinDate`와 오늘 날짜를 견주어야 나온다(`spec-fixed.md` 2장). 화면이 날짜를 알면 날짜 출처가 여러 곳이 되어, 서버 판정으로 바꿀 때 화면까지 고쳐야 한다.

**2. 결정**

`RouletteManager`가 자기 `IDateProvider`로 계산해 읽기 전용으로 내어 준다: `RemainingCount`, `DailySpinCount`, `CanSpin`, `GetSlot(int)`. 화면과 `SpinRouletteUseCase`는 날짜를 모른다.

이유: 날짜 출처를 Manager 한 곳에 모으면 화면이 서버 판정과 무관해진다.

고르지 않은 안: 화면이 `IDateProvider`를 직접 부른다 — 날짜 출처가 퍼진다.

**3. 장단점**

- 장점: 날짜 출처가 Manager 한 곳이다. 화면은 값을 읽고 그리기만 한다.
- 단점: Manager의 읽기 전용 프로퍼티가 늘어난다. 출석 Manager와 같은 크기다.

### ADR-4. 엔티티가 오늘 날짜를 어떻게 받는가 (T4)

**상태: 확정 (ADR-9의 결과)**

**1. 맥락**

엔티티가 시계를 들고 있으면 EditMode 테스트에서 날짜를 바꾸기 어렵다. 하루 횟수는 데이터 에셋에 있어(`spec-fixed.md` 3장) 엔티티가 알면 에셋이 바뀔 때마다 엔티티도 바뀐다.

**2. 결정**

`Roulette`의 규칙 메서드가 오늘 날짜와 하루 횟수를 인자로 받는다.

```csharp
public int GetUsedCount(DateTime today);
public int GetRemainingCount(DateTime today, int dailyCount);
public bool CanSpin(DateTime today, int dailyCount);
public bool TrySpin(DateTime today, int dailyCount);
```

생성자는 `Roulette(int usedCount = 0, DateTime? lastSpinDate = null)`이고, `usedCount < 0`이거나 「0회 ⇔ 날짜 없음」을 어기면 예외를 던진다(`spec-fixed.md` 4장 깨짐의 기준).

이유: 엔티티를 시계와 기획 값에서 떼어 놓으면 테스트가 값만 넘기면 된다.

고르지 않은 안: 엔티티가 `IDateProvider`를 들고 하루 횟수도 아는 구조 — 엔티티가 시계와 기획 값에 묶인다.

**3. 장단점**

- 장점: 엔티티가 순수하다. 날짜와 횟수 값만 넘겨 경계(자정 직전·직후, 하루 횟수 변경)를 확인할 수 있다.
- 단점: 호출할 때마다 인자 두 개를 넘겨야 한다. Manager가 이 두 값을 한 곳에서 채워 넘기는 것으로 막는다.

### ADR-5. 앱 복귀를 누가 감지하고 이벤트를 내는가 (T5)

**상태: 확정**

**1. 맥락**

앱을 켜 둔 채 자정을 넘기거나 백그라운드에서 돌아오면 `RedDot`과 열린 창이 낡는다(`spec-fixed.md` 5·6장). 감시용 `Update`는 두지 않기로 했다.

**2. 결정**

`RouletteManager`가 `OnApplicationFocus(true)`에서 날짜를 다시 판정한다. 직전에 알린 「오늘 남은 횟수」와 다르면 변경 이벤트 `OnRouletteChanged`를 한 번 낸다. 같으면 아무것도 하지 않는다.

이유: 이벤트가 한 곳에서 한 번만 나가야 `RedDot`과 팝업이 같은 시점에 갱신된다. 조건을 「돌릴 수 있는가」가 아니라 「남은 횟수」로 잡은 것은, 남은 횟수가 1에서 3으로 돌아와도 돌릴 수 있다는 점은 같아서 정의서 문장대로면 이벤트가 나지 않고 `RemainingText`가 「1/3」으로 남기 때문이다.

고르지 않은 안: 화면(HUD 버튼, 팝업)이 각자 감지한다 — 감지가 두 곳에 퍼지고 이벤트가 두 번 날 수 있다.

**3. 장단점**

- 장점: 갱신 시점이 하나이고 `Update`를 쓰지 않는다. 남은 횟수가 바뀌는 모든 경우를 잡는다.
- 단점: `OnApplicationFocus`는 MonoBehaviour 콜백이라 EditMode로 확인할 수 없다. 기기 날짜를 바꿔 Play로 확인한다(「정의서와 다른 곳」).

### ADR-6. 당첨 칸을 뽑는 난수를 어디서 얻는가 (T6)

**상태: 확정**

**1. 맥락**

가중치 35·30·20·10·4·1로 한 칸을 뽑는다(`spec-fixed.md` 2장). `4.Domain`은 Unity를 모른다(`.claude/rules/outgame.md`). 테스트는 난수를 고정할 수 있어야 한다.

**2. 결정**

`RouletteRewardTableSO`에 `TotalWeight`와 `int PickSlotIndex(double roll)`을 둔다. `roll`은 `0 이상 TotalWeight 미만`이고, 가중치를 앞 칸부터 더해 가며 처음으로 `roll`을 넘는 칸의 번호를 돌려준다. 범위 밖 값은 `ArgumentOutOfRangeException`이다. `RouletteManager`가 `System.Random` 하나를 들고 `NextDouble() * TotalWeight`를 만들어 넘기는 `int PickSlotIndex()`를 낸다.

이유: 난수를 값으로 받으면 Domain이 순수하게 남고, 가중치를 가진 표가 뽑기까지 맡으면 규칙과 데이터가 한 곳에 있다.

고르지 않은 안:
- 엔티티나 표가 `UnityEngine.Random`을 직접 부른다 — Domain이 Unity에 기대고 테스트에서 값을 고정할 수 없다.
- `IRandom` 약속을 둔다 — 값 하나를 넘기는 일에 약속과 구현 두 파일을 더하는 것은 크다.

**3. 장단점**

- 장점: 첫 칸, 칸 경계, 마지막 칸을 값만 넘겨 EditMode로 확인한다. 가중치 합이 100이 아니어도 구간이 맞는다.
- 단점: 정의서 7장은 뽑기를 `Roulette` 엔티티에 두었다(「정의서와 다른 곳」). 난수 만들기는 Manager 안에 남아 EditMode로 확인할 수 없다. 합이 0인 표는 `Validate`가 먼저 막는다.

### ADR-7. 회전 연출을 어디에 두는가 (T7)

**상태: 확정**

**1. 맥락**

당첨 칸이 먼저 정해지고 `Wheel`이 그 칸이 `Pin` 아래에 오도록 약 3초 돌고 멈춘다(`spec-fixed.md` 5장). 이 프로젝트는 DOTween을 쓴다(`DamageFloater`, `CameraShakeFeedback`). 연출은 규칙을 알 필요가 없다.

**2. 결정**

`UI_RoulettePopup`이 당첨 칸 번호를 받아 `Wheel`을 DOTween으로 돌린다. 각도는 칸 번호에서 계산한다(칸 사이 간격과 시작 각도는 구현 때 프리팹으로 확인한다, `spec-fixed.md` 11장).

- 도는 동안 `_isSpinning` 표시를 둔다. 변경 이벤트로 `Refresh`가 불려도 `RemainingText`만 바꾸고 `SpinButton`과 `MessageText`는 건드리지 않는다. 트윈이 끝나면 `_isSpinning`을 풀고 결과 문구와 버튼 상태를 맞춘다.
- 회전 중 창이 꺼지면 `OnDisable`이 트윈을 끊고 `Wheel`을 당첨 각도에 맞춘 뒤 `_isSpinning`을 푼다. 트윈에는 `SetLink(gameObject)`를 건다.

이유: 연출은 화면 계층의 일이고 당첨 칸 번호만 알면 된다. 규칙 쪽(Domain, Manager)에 연출을 들이지 않는다.

고르지 않은 안: 회전만 맡는 컴포넌트를 따로 둔다 — 각도 계산이 길어지면 그때 가르면 된다. 지금은 파일만 늘어난다.

**3. 장단점**

- 장점: 연출이 화면 한 곳에 모이고 Domain은 연출을 모른다. 회전 중 창이 꺼져도 상태가 꼬이지 않는다.
- 단점: 각도 계산과 트윈은 EditMode로 확인할 수 없고 Play와 세로 화면 캡처로 확인한다. `Refresh`가 돌리는 중인지에 따라 갈리므로 `UI_RoulettePopup`이 출석 팝업보다 길어진다. 회전 중 `CloseButton`은 비활성으로 두기로 했지만(아래 「미결 4곳의 확정」), 다른 경로로 창이 꺼질 수 있으므로 위 `OnDisable` 처리는 둔다.

### ADR-8. 돌리기 처리와 연출 시작을 누가 잇는가 (T8)

**상태: 확정 (ADR-9의 결과)**

**1. 맥락**

돌리기는 Manager 둘(`RouletteManager`, `CurrencyManager`)을 엮는 일이다. 매니저끼리는 서로 부르지 않는다(`.claude/rules/outgame.md`). 화면은 결과를 얻자마자 연출을 시작해야 한다.

**2. 결정**

`SpinRouletteUseCase`가 `bool CanExecute()`와 `bool Execute(out int slotIndex)`를 가진다. 순서는 아래와 같다.

1. `CanExecute`로 두 Manager가 있고 `CanSpin`인지 본다.
2. `RouletteManager.PickSlotIndex()`로 당첨 칸을 뽑고 보상을 읽어 둔다.
3. `RouletteManager.TrySpin()`으로 횟수를 기록하고 저장한다. 이때 변경 이벤트가 난다.
4. 읽어 둔 보상을 `CurrencyManager.Add`로 지급한다.
5. 화면은 `out slotIndex`로 회전을 시작한다.

이유: 두 Manager를 잇는 일은 UseCase의 몫이고(규칙 문서), 호출 결과로 칸 번호를 돌려주면 화면이 이벤트 순서를 신경 쓰지 않아도 된다. 기록·저장을 지급보다 먼저 하는 순서는 출석 `ClaimAttendanceUseCase`와 같다.

고르지 않은 안: Manager가 이벤트로 당첨 칸을 화면에 알린다 — 변경 이벤트와 당첨 이벤트의 순서가 꼬일 수 있다.

**3. 장단점**

- 장점: 한 번의 호출 결과로 연출을 시작한다. 기록 뒤에 지급하는 순서가 한 곳에서 지켜진다. 돌리는 중 앱이 꺼져도 횟수와 보상을 잃거나 두 번 받지 않는다.
- 단점: UseCase가 싱글톤 Manager를 직접 부르므로 EditMode로 확인할 수 없다. 돌릴 때 지급되는 보상이 뽑아 둔 칸의 것인지는 Play에서 젬 증가량으로 확인한다. 변경 이벤트는 `Execute` 안에서 연출이 시작되기 전에 나므로, 화면은 `Execute`를 부르기 직전에 ADR-7의 `_isSpinning`을 켜 두고 결과가 `false`면 다시 꺼야 한다.

### ADR-9. 전체 구조 — 파일, 폴더, 이름, 씬 배치 (T9)

**상태: 확정**

**1. 맥락**

룰렛은 상태가 작다(횟수와 날짜). 그래도 규칙(남은 횟수, 하루 바뀜), 기획 값 표(칸 6개, 가중치), 저장, 두 Manager를 엮는 지급이 모두 있다. 가장 비슷한 도메인은 출석이다. 출석은 항목이 7칸으로 고정된 엔티티형이다. 룰렛이 출석과 다른 점은 칸이 가중치를 가진다는 것과 하루에 여러 번 돌린다는 것이다.

**2. 결정**

**안 A(엔티티형)**로 간다. 출석과 같은 5계층 모양이다.

이유는 셋이다. 첫째, `.claude/rules/outgame.md`가 그리는 모양 그대로라 읽고 검수하기 쉽다. 둘째, 상태가 두 값뿐이라 값 객체 스냅샷을 따로 둘 이유가 없다. 셋째, 서버로 바꿀 자리가 이미 `IDateProvider`와 `IRouletteRepository` 두 곳으로 나뉘어 있다.

세 안을 일곱 가지 기준으로 비교한 결과다.

| 기준 | 안 A. 엔티티형 (채택) | 안 B. 값 객체와 스냅샷형 | 안 C. 서비스 통합형 |
| --- | --- | --- | --- |
| 1. 데이터 구조 | `Roulette`(상태 둘)과 표 `RouletteRewardTableSO` | 불변 `RouletteState`와 화면용 `RouletteSnapshot` 값 객체 | `IRouletteService`가 상태를 숨겨 들고 있다 |
| 2. 저장소 변경지점 | `IRouletteRepository` 구현 하나(`PlayerPrefsRouletteRepository`) | 같다(저장소는 값 객체를 저장) | 서비스 구현이 저장까지 맡아 저장소 약속이 따로 없다 |
| 3. 매니저 변경지점 | `RouletteManager`가 엔티티를 들고 이벤트를 낸다 | `RouletteManager`가 값 객체를 교체하며 이벤트를 낸다 | `RouletteManager`가 서비스를 불러 이벤트만 낸다 |
| 4. 핵심 동작 | 엔티티 `TrySpin`, 표 `PickSlotIndex`. 서버 판정은 `IDateProvider` 구현만 바꾼다 | 순수 함수가 새 상태를 돌려준다 | 서비스 `Spin`이 판정·지급·저장. 서버 판정은 서비스 구현을 통째로 바꾼다 |
| 5. 화면 구조 | 팝업과 버튼이 Manager의 읽기 전용 값을 읽는다 | 화면이 스냅샷을 받아 그리기만 한다 | 화면이 서비스 결과를 그린다 |
| 6. 기존 패턴과의 일관성 | 출석·업그레이드와 같다 | 새 모양이라 규칙 문서에 없다 | `IAuthService` 선례만 있고 재화 쪽과 다르다 |
| 7. 테스트 용이성 | 엔티티와 표를 값만 넘겨 EditMode로 확인 | 순수 함수라 쉽다 | 서비스가 Manager 지급까지 알아 EditMode가 어렵다 |

고르지 않은 안:
- 안 B — 규칙 문서의 엔티티 모양에서 벗어나고, 상태가 두 값뿐인데 값 객체가 두 벌(`RouletteState`, `RouletteSnapshot`)이 된다. 순수 함수로 테스트가 쉬운 장점은 포기한다.
- 안 C — 서버로 옮길 때 서비스 구현 하나만 바꾸면 되는 장점이 있다. 그러나 이번에는 로컬 저장이고(ADR-11), 서비스가 판정·지급·저장을 모두 알면 EditMode가 어렵다. 포기한다.

구성은 아래와 같다.

```
Assets/01_Script/Outgame/Roulette/
  2.UseCase/    SpinRouletteUseCase            // CanExecute / Execute(out slotIndex). 두 Manager를 잇는다. (ADR-8)
  3.Manager/    RouletteManager                // SingletonBehaviour<T>. 상태, 저장, 이벤트, 앱 복귀, 난수. (ADR-3, 5, 6)
  4.Domain/     Roulette                       // 엔티티. 횟수 규칙. (ADR-4)
                IReadOnlyRoulette              // 읽기 전용 약속
                IRouletteRepository            // 저장소 약속
                RouletteSlot                   // 한 칸의 기획 값(종류, 개수, 가중치)
                RouletteRewardTableSO          // 6칸, 하루 횟수, Validate, TotalWeight, PickSlotIndex (ADR-2, 6)
  5.Repository/ PlayerPrefsRouletteRepository  // {이메일}_Roulette_UsedCount, _LastSpinDate
Assets/01_Script/UI/Roulette/
                UI_RoulettePopup               // 창, 회전 연출 (ADR-7)
                UI_RouletteButton              // HUD 버튼, RedDot
Assets/07_Data/RouletteRewardTable.asset       // 6칸과 하루 횟수 3
Assets/01_Script/Tests/Editor/Roulette/        // 엔티티, 표, 저장소 테스트
```

- `IDateProvider`, `DeviceDateProvider`는 출석 도메인의 것을 쓴다(ADR-1). 룰렛 폴더에 새로 만들지 않는다.
- 참조 방향은 UI → UseCase → Manager → Domain이다. Manager끼리는 부르지 않는다.
- `RouletteManager`는 `OnAwake`에서 `PlayerPrefsRouletteRepository`를 만든다(규칙 문서의 예외 2). 로그인한 계정이 없으면 경고를 남기고 `LoginScene`을 연다(출석과 같다).
- 씬 배치: `RouletteManager`는 `GameScene`의 `--- Manager ---` 아래에 둔다. `DontDestroyOnLoad`는 쓰지 않는다. `UI_RouletteButton`은 `HUD` 상단 오른쪽에 둔다. `UI_RoulettePopup`은 `--- UI ---` 아래에 이미 놓여 있다. 씬과 프리팹은 Editor에서 고친다.

**3. 장단점**

- 장점: 출석 코드를 읽는 사람이 바로 읽을 수 있고 테스트 모양도 출석과 같다. 서버로 바꿀 자리가 두 곳(`IDateProvider`, `IRouletteRepository`)으로 정해져 있다.
- 단점: 칸의 종류가 Gold·Gem에 묶여 새 보상 종류(아이템 등)를 더하려면 표와 `Currency` 지급을 함께 고쳐야 한다. 횟수 판정까지 서버에 맡기려면 `IDateProvider`만으로 끝나지 않고 `Roulette`와 `IRouletteRepository`를 다시 정해야 한다. 후속 수정: `CLAUDE.md`의 「범위」(룰렛을 「만드는 것」으로)와 용어 표에 룰렛을 넣는 것은 구현에 들어가기 전에 사용자가 정한다.

### ADR-10. 프리팹의 임시 글을 누가 정리하는가 (T10)

**상태: 확정**

**1. 맥락**

`UI_RoulettePopup`에 `Amount0`~`Amount5`(1·2·3·5·10·30)와 `RemainingText`(「남은 횟수: 3/3」)의 임시 글이 박혀 있다. 에셋 값과 다를 수 있다. 프리팹을 읽어 보니 출석처럼 꺼 둘 연출 요소의 이름(`Confetti` 같은)은 없다.

**2. 결정**

`UI_RoulettePopup`이 `Start`에서 에셋 값으로 `Amount0`~`Amount5`를 덮어쓰고, 갱신할 때마다 `RemainingText`를 맞춘다. 프리팹 파일은 고치지 않는다.

이유: 프리팹은 받은 그대로 두고 설정을 코드에서 맞추는 것이 출석과 같은 원칙이다.

고르지 않은 안: 프리팹을 손으로 고친다 — 위 원칙에 어긋나고, 에셋 값이 바뀔 때마다 프리팹도 다시 고쳐야 한다.

**3. 장단점**

- 장점: 기획 값을 에셋에서만 바꿔도 화면이 맞는다. 프리팹 파일을 건드리지 않는다.
- 단점: Editor에서 프리팹만 열면 임시 글이 보인다. Play에서 덮어써진다.

### ADR-11. 이번 저장 범위 (T11)

**상태: 확정**

**1. 맥락**

`CLAUDE.md`의 「만드는 것」에는 게임 서버 저장이 있다. 출석은 이미 로컬 `PlayerPrefs`로 저장하기로 했다(출석 ADR-8). 사용자가 룰렛도 계정별 `PlayerPrefs`로 저장하기로 정했다(`spec-fixed.md` 4장). 서버 저장까지 이번에 할지 범위를 정해야 한다.

**2. 결정**

이번 룰렛은 로컬 `PlayerPrefs`로 저장한다. 서버 저장과 서버 날짜 판정은 별도 작업이다. 서버로 옮길 때는 `IRouletteRepository`와 `IDateProvider`의 구현만 바꾼다.

이유: 사용자가 로컬 저장으로 정했고, 서버 쪽 약속이 정해져 있지 않다.

고르지 않은 안: 이번에 서버 저장까지 넣는다 — 범위가 커지고 서버 쪽 약속이 정해져 있지 않다.

**3. 장단점**

- 장점: 범위가 작고 저장 방식 교체 지점이 둘로 정해져 있다.
- 단점: 기기 시계를 조작하면 하루에 여러 번 돌릴 수 있다. 서버 판정 전까지 막지 않는다(`spec-fixed.md` 2장).

---

## 미결 4곳의 확정

`spec-fixed.md` 5장의 [미결] 4곳은 구조 결정이 아니라 화면 규칙이다. 사용자가 「추천대로」라고 정해서 아래와 같이 확정한다. 같은 내용을 사용자의 요청으로 `spec-fixed.md` 5장에도 [추천 확정]으로 반영했다.

| # | 항목 | 확정 | 이유 |
| --- | --- | --- | --- |
| 1 | 돌릴 수 있을 때 `MessageText`의 기본 문구 | 「룰렛을 돌려 젬을 받으세요.」 | 출석의 기본 문구(「오늘 출석 보상을 받으세요.」)와 같은 꼴이다. |
| 2 | 돌리는 중 `MessageText` | 이전 문구를 그대로 둔다. 결과 문구는 `Wheel`이 멈춘 뒤에 바꾼다. | 결과를 미리 보이면 회전의 긴장이 없어진다. ADR-7의 `_isSpinning` 처리와 맞는다. |
| 3 | 회전 중 `CloseButton` | 비활성으로 두고 멈춘 뒤 다시 활성으로 한다. | 창이 꺼진 채 연출이 끊기는 일을 막는다. 보상은 이미 지급돼 있다. ADR-7의 `OnDisable` 처리는 다른 경로로 창이 꺼질 때를 위해 그대로 둔다. |
| 4 | 마지막 횟수를 쓴 돌림의 결과 문구 | 「+N 젬을 받았어요!」 대신 「오늘 횟수를 모두 썼어요. 내일 또 오세요!」를 보인다. | 정의서 6장의 「횟수를 모두 쓴 날」 문구와 같다. 받은 젬 개수는 HUD 잔액과 `Wheel`이 멈춘 칸으로 알 수 있다. |
