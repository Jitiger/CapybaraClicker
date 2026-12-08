# 피버 모드 PRD

정의서(`spec-fixed.md`)와 다르면 이 문서를 따른다.

규칙과 화면의 근거는 `spec-fixed.md`다. 이 문서는 그 규칙을 **어떤 구조로** 만들지를 정한다.

## 정의서와 다른 곳 (정의서는 고치지 않았다)

- 없다. 모든 ADR이 정의서 12장의 추천과 같게 정해졌다.

## 1. 개요

- **목적**: 손으로 누르는 재미에 짧은 보상 구간을 더한다. 30번 누르면 10초 동안 대미지와 골드가 두 배가 된다.
- **진입**: 따로 없다. `GameScene`의 HUD에 게이지가 늘 떠 있다.
- **핵심 규칙**: 손 클릭만 모은다 · 30번에 켜진다 · 켜는 클릭은 평소 대미지다 · 피버 중 2배 · 10초 뒤 0으로 돌아간다.
- **성공 기준**: EditMode 테스트 통과, 세로 화면(1080×2400)에서 Play로 게이지·배너·숫자 두 배를 눈으로 확인.

## 2. 사용자 스토리

- 플레이어로서, 쉬지 않고 누른 보람이 눈에 보이게 게이지가 차는 것을 보고 싶다.
- 플레이어로서, 피버가 언제 끝나는지 게이지로 알고 다시 모을 때를 알고 싶다.
- 기획자로서, 몇 번에 차고 몇 초인지를 코드를 고치지 않고 에셋에서 바꾸고 싶다.

## 3. 기술 결정 (ADR)

### ADR-1 (T1): 대미지 배수를 어디서 곱하는가

상태: 확정

- **Context**: `.claude/rules/ingame.md`는 「대미지는 모두 `Capybara.Hit(ClickInfo)` 한 곳으로 들어간다」고 못 박는다. 손 클릭은 `Clicker`, 오리는 `AutoClicker`가 각각 `ClickInfo`를 만들어 `Hit`에 넘긴다.
- **Decision**: `Capybara.Hit`이 `FeverManager.Instance.Fever.DamageMultiplier`를 읽어 곱한 `ClickInfo`를 새로 만들고, 골드와 연출에 그 값을 쓴다.
- **Alternatives**: `Clicker`와 `AutoClicker` 둘 다에서 곱하기 — 같은 규칙이 두 곳에 생기고 입력 클래스가 대미지를 손대게 되어 규칙을 어긴다. `FeedbackContainer`에서 곱하기 — 연출만 커지고 골드는 그대로가 된다.
- **Consequences**: 두 입력에 한 번에 걸리고 골드도 함께 두 배가 된다. 단점은 인게임 코드가 아웃게임의 `FeverManager`를 알게 되는 것이다. `CurrencyManager`·`UpgradeManager`를 이미 읽고 있으므로 결이 같다.

### ADR-2 (T2): 게이지를 채우라고 누가 말하는가

상태: 확정 (ADR-1의 결과)

- **Context**: 손 클릭만 게이지를 채운다(R1·R2). `ClickInfo`에는 이미 `ClickType`(Manual·Auto)이 들어 있다.
- **Decision**: `Capybara.Hit`이 `clickInfo.ClickType == ClickType.Manual`일 때만 `FeverManager.Instance.TryCharge()`를 부른다.
- **Alternatives**: `Clicker`가 직접 `TryCharge` — 입력 클래스는 `ClickInfo`만 만들어 넘긴다는 규칙을 어긴다.
- **Consequences**: 한 줄로 두 규칙이 지켜진다. 단점은 `Hit`이 하는 일이 하나 더 늘어나는 것이다.

### ADR-3 (T1·R4): 배수를 읽는 자리와 충전 순서

상태: 확정

- **Context**: 30번째 클릭은 피버를 켜지만 그 클릭의 대미지는 평소대로여야 한다(R4).
- **Decision**: `Hit`은 **배수를 먼저 읽고** 그다음에 `TryCharge`를 부른다.
- **Alternatives**: 충전을 먼저 하기 — 켜는 클릭부터 2배가 되어 R4를 어긴다.
- **Consequences**: 순서 한 줄이 규칙이 된다. 이 순서를 뒤집으면 테스트가 아니라 Play에서만 드러나므로 `Hit`에 주석으로 이유를 남긴다.

### ADR-4 (T3): 시간을 누가 흘리는가

상태: 확정

- **Context**: 엔티티는 Unity를 모른다(`.claude/rules/outgame.md` 4.Domain).
- **Decision**: `Fever.Tick(float seconds)`가 남은 시간을 줄이고, `FeverManager.Update`가 `Tick(Time.deltaTime)`을 부른다. `Tick`은 상태가 바뀌었을 때만 `true`를 돌려준다.
- **Alternatives**: 코루틴 — 멈추고 다시 켜는 관리가 늘어난다. 엔티티가 `Time`을 직접 읽기 — 4.Domain이 Unity를 알게 되고 테스트가 시계에 매인다.
- **Consequences**: EditMode에서 `Tick(3f)`처럼 초를 넣어 시간을 다 확인할 수 있다. 단점은 `Update`가 하나 늘어나는 것이다. 피버 중이 아니면 바로 돌아오므로 비용은 작다.

### ADR-5 (T4): 화면을 언제 다시 그리는가

상태: 확정

- **Context**: 출석 화면이 이미 매니저의 변경 이벤트로만 다시 그린다.
- **Decision**: `FeverManager.OnFeverChanged` 이벤트로만 `UI_FeverGauge.Refresh()`를 부른다. 화면은 `Update`에서 값을 읽지 않는다.
- **Alternatives**: UI의 `Update`에서 매 프레임 읽기 — 값이 안 바뀌는 대부분의 프레임에도 글자를 새로 쓴다.
- **Consequences**: 갱신하는 곳이 한 군데다. 피버 중에는 매 프레임 이벤트가 나므로 사실상 매 프레임 그린다. 피버는 10초뿐이라 그대로 둔다.

### ADR-6 (T5): 기획 값 검증을 어디에 두는가

상태: 확정

- **Context**: 출석은 표 검증을 `AttendanceRewardTableSO`에 뒀다. 피버 값은 표가 아니라 값 셋이다.
- **Decision**: `Fever` 생성자가 `FeverSpec`을 받아 검사하고, 어기면 던진다. `FeverManager`는 `Awake`에서 `Fever`를 만들며 그 예외를 그대로 낸다.
- **Alternatives**: `FeverSpecSO`에 정적 검사 — 출석과 같아지지만, 값이 셋뿐이라 엔티티가 자기 규칙을 지키는 쪽이 짧다.
- **Consequences**: 잘못된 값이면 Play 시작과 동시에 드러난다. 단점은 출석과 검증 자리가 다른 것이다. 이유를 PRD에 남겨 둔다.

### ADR-7 (T6): 전체 구조와 파일·폴더·이름

상태: 확정

- **Context**: `.claude/rules/outgame.md`의 다섯 계층. 피버는 저장이 없고 매니저 하나로 끝난다.
- **Decision**:

```
Assets/01_Script/Outgame/Fever/
  3.Manager/FeverManager.cs      싱글톤. Fever를 들고 Update로 시간을 흘리고 이벤트를 낸다
  4.Domain/Fever.cs              규칙을 가진 엔티티
  4.Domain/IReadOnlyFever.cs     읽기 전용 약속
  4.Domain/FeverSpec.cs          기획 값 한 벌(직렬화용)
  4.Domain/FeverSpecSO.cs        기획 값 에셋
Assets/01_Script/UI/Fever/UI_FeverGauge.cs
Assets/01_Script/Tests/Editor/Fever/FeverTests.cs
Assets/07_Data/FeverSpec.asset
```

- **Alternatives**: 값 객체형(불변 `Fever`를 새로 만들어 돌려주기) — `Update`마다 새 값을 만들게 된다. 서비스 통합형(`IFeverService`) — 서버로 옮길 일이 없어 약속만 늘어난다.
- **Consequences**: 출석·업그레이드와 같은 모양이라 읽기 쉽다. `5.Repository`와 `2.UseCase`는 만들지 않는다.

## 4. Out of Scope

| # | 넣지 않는 것 | 이유 |
| --- | --- | --- |
| 1 | 피버 시작·종료 연출과 소리 | 정의서 5장 「이번에 넣지 않는 것」 |
| 2 | 게이지가 찰 때의 보간 애니메이션 | 같음. `fillAmount`를 바로 넣는다 |
| 3 | 피버 남은 시간 숫자 표시 | 게이지로 충분하다 |
| 4 | 피버 상태 저장 | 정의서 4장. 한 판 안에서만 이어진다 |
| 5 | 피버 중 자동 공격 속도 증가 | 정의서에 없다. 배수만 건다 |
| 6 | 피버 게이지를 젬으로 즉시 채우기 | 정의서에 없다 |
| 7 | 피버 중복·연장 | R6으로 막는다 |
| 8 | 업그레이드로 피버 값 바꾸기 | 정의서에 없다. 값은 에셋 하나다 |
| 9 | 피버 통계(발동 횟수 등) | 「통계 화면」은 `CLAUDE.md` 범위 밖이다 |
| 10 | 백그라운드에서도 시간이 흐르게 하기 | `Time.deltaTime`만 쓴다. 에디터에서 확인하지 않는다 |

## 5. 용어 정의

`spec-fixed.md` 8장과 같다.
