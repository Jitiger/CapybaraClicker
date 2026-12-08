# 피버 모드 이슈 분해

근거: `prd.md`, `spec-fixed.md`. 구현 코드는 이 문서에 없다.

## 원칙

- 이슈마다 하나의 동작을 정하고, 그 동작에 필요한 계층(Domain, Manager, UI, 인게임)을 모두 지나간다.
- 이슈마다 「이 이슈만 끝내도 화면에서 보여 줄 수 있는 동작이 있는가」를 묻는다.
- 앞 이슈의 결과를 쓰는 순서로 놓는다.

## 모든 이슈의 공통 완료 조건

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- `4.Domain`이나 테스트를 고쳤다면 EditMode 테스트가 모두 통과한다. 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
- 화면을 건드렸다면 세로 화면(1080×2400)에서 확인한다.
- 코드 규칙은 `CLAUDE.md`와 `.claude/rules`를 따른다.

## 순서 한눈에 보기

| # | 제목 | 이 이슈만 끝내도 화면에서 보여 줄 수 있는 동작 | 쓰는 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 카피바라를 누르면 피버 게이지가 찬다 | 누를 때마다 `3%`, `6%`…로 오른다. 오리는 채우지 않는다 | — |
| 2 | 30번 채우면 피버가 시작되어 대미지가 두 배가 된다 | 30번째 클릭 뒤 배너가 뜨고 `MAX!`가 보이며, 다음 클릭부터 골드와 숫자가 두 배다 | 1 |
| 3 | 피버가 10초 동안 줄어들다 끝나면 비고 다시 모은다 | 피버 중 게이지가 줄고, 10초 뒤 배너가 사라지며 `0%`부터 다시 모은다 | 2 |

## 이슈 1. 카피바라를 누르면 피버 게이지가 찬다

### 설명

손으로 누른 클릭만 게이지를 한 칸 채우고, 그 비율이 `UI_FeverGauge`의 `Fill`과 `Percent`에 보인다. 오리의 자동 공격은 채우지 않는다.

지나가는 계층: `4.Domain`(`Fever`, `IReadOnlyFever`, `FeverSpec`, `FeverSpecSO`) → `3.Manager`(`FeverManager`의 `TryCharge`와 변경 이벤트) → `1.Presentation`(`UI_FeverGauge`) → 인게임(`Capybara.Hit`이 `ClickType.Manual`일 때만 충전).

구현 때 확인할 것: `UI_FeverGauge` 프리팹의 `Gauge/Fill`·`Gauge/Percent` 이름, `ClickInfo`의 `ClickType`, `Assets/07_Data`에 만들 `FeverSpec.asset`.

### 완료 조건 (EditMode 테스트)

- Given 모은 것이 없는 피버에서, When `TryCharge`를 한 번 하면, Then `ChargedCount`가 1이 되고 `true`를 돌려준다.
- Given 30번 중 한 번 모은 피버에서, When `GaugeRatio`를 읽으면, Then `1/30`이다.
- Given 30번 중 한 번 모은 피버에서, When `PercentText`를 읽으면, Then `"3%"`다.
- Given 모은 것이 없는 피버에서, When `PercentText`를 읽으면, Then `"0%"`다.
- Given 필요한 클릭 수가 0 이하인 기획 값으로, When `Fever`를 만들면, Then `ArgumentOutOfRangeException`이 난다.
- Given 기획 값이 `null`일 때, When `Fever`를 만들면, Then `ArgumentNullException`이 난다.

### 완료 조건 (Play로 확인)

- Given `GameScene`을 시작했을 때, When 아무것도 누르지 않으면, Then 게이지는 `0%`이고 `Banner`는 꺼져 있다.
- Given `0%`일 때, When 카피바라를 한 번 누르면, Then `Percent`가 `3%`가 되고 `Fill`이 그만큼 찬다.
- Given 게이지가 차 있을 때, When 오리가 때리면, Then 게이지가 그대로다.

## 이슈 2. 30번 채우면 피버가 시작되어 대미지가 두 배가 된다

### 설명

30번째 손 클릭에서 피버가 켜져 배너가 뜨고 `Percent`가 `MAX!`가 되며 `Fill` 그림이 `FeverGaugeFill_Fever`로 바뀐다. 피버 중에는 손 클릭과 오리 공격의 대미지와 골드가 두 배이고, 눌러도 게이지는 더 차지 않는다. 피버를 켜는 그 클릭만은 평소 대미지다.

이슈 1에서 만든 `Fever`에 `IsActive`와 `DamageMultiplier`를 더하고, `Capybara.Hit`이 배수를 먼저 읽고 곱한 뒤 충전하게 고친다. 화면은 피버 상태에 따라 그림과 글자, 배너를 바꾼다.

### 완료 조건 (EditMode 테스트)

- Given 29번 모은 피버에서, When 한 번 더 모으면, Then `IsActive`가 `true`가 되고 `RemainingSeconds`가 10이다.
- Given 29번 모은 피버에서, When 한 번 더 모으기 **전에** `DamageMultiplier`를 읽으면, Then 1이다.
- Given 피버 중일 때, When `DamageMultiplier`를 읽으면, Then 2다.
- Given 피버 중일 때, When `TryCharge`를 하면, Then `false`를 돌려주고 `ChargedCount`가 그대로다.
- Given 피버 중일 때, When `PercentText`를 읽으면, Then `"MAX!"`다.
- Given 지속 시간이 0 이하인 기획 값으로, When `Fever`를 만들면, Then `ArgumentOutOfRangeException`이 난다.
- Given 대미지 배수가 1 이하인 기획 값으로, When `Fever`를 만들면, Then `ArgumentOutOfRangeException`이 난다.

### 완료 조건 (Play로 확인)

- Given `0%`에서 시작해, When 카피바라를 30번 누르면, Then `Banner`가 켜지고 `Percent`가 `MAX!`가 되며 `Fill` 그림이 `FeverGaugeFill_Fever`로 바뀐다.
- Given 30번째 클릭에서, When 올라간 골드를 보면, Then 평소와 같은 양이다.
- Given 피버 중일 때, When 카피바라를 한 번 누르면, Then 골드가 평소의 두 배만큼 오르고 대미지 숫자도 두 배다.
- Given 피버 중일 때, When 오리가 때리면, Then 골드가 평소의 두 배만큼 오른다.
- Given 피버 중일 때, When 카피바라를 눌러도, Then 게이지는 더 차지 않는다.

## 이슈 3. 피버가 10초 동안 줄어들다 끝나면 비고 다시 모은다

### 설명

피버 중에는 게이지가 남은 시간의 비율로 줄어든다. 10초가 지나면 피버가 끝나 배너가 꺼지고 게이지가 `0%`가 되며, 그다음 손 클릭부터 다시 모은다.

`Fever.Tick(float)`과 `FeverManager.Update`를 더하고, 상태가 바뀐 프레임에만 이벤트를 낸다.

### 완료 조건 (EditMode 테스트)

- Given 피버가 막 켜졌을 때, When `Tick(4f)`를 하면, Then `RemainingSeconds`가 6이고 `GaugeRatio`가 `0.6`이며 `true`를 돌려준다.
- Given 피버가 막 켜졌을 때, When `Tick(10f)`를 하면, Then `IsActive`가 `false`, `ChargedCount`가 0, `RemainingSeconds`가 0이다.
- Given 피버가 끝난 뒤에, When `TryCharge`를 하면, Then `ChargedCount`가 1이 되고 다시 모이기 시작한다.
- Given 피버 중이 아닐 때, When `Tick(1f)`를 하면, Then `false`를 돌려주고 아무것도 바뀌지 않는다.
- Given 피버 중일 때, When `Tick(0f)`나 `Tick(-1f)`를 하면, Then `false`를 돌려주고 남은 시간이 그대로다.

### 완료 조건 (Play로 확인)

- Given 피버가 막 켜졌을 때, When 가만히 두고 보면, Then 게이지가 10초에 걸쳐 줄어든다.
- Given 피버가 켜진 지 10초가 지났을 때, When 화면을 보면, Then `Banner`가 꺼지고 `Percent`가 `0%`이며 `Fill` 그림이 `Main_FeverGaugeFill`로 돌아온다.
- Given 피버가 끝난 뒤에, When 카피바라를 한 번 누르면, Then `Percent`가 `3%`가 된다.
