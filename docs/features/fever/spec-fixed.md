# 피버 모드 확정 정의서

`spec-original.md`를 바탕으로 질문과 답을 거쳐 확정한 정의서다. 1~6장은 확정한 규칙이다. 표시가 없는 항목은 사용자가 직접 정한 것이고 **[추천 확정]**은 사용자가 추천대로 맡긴 것이다. 7장, 9장, 10장, 11장은 확정이 아니라 제안 초안이다. 구조 결정은 12장을 PRD와 ADR로 정한 뒤 확정한다.

## 1. 개요

카피바라를 손으로 누르면 피버 게이지가 찬다. 게이지가 가득 차면 10초 동안 피버 모드가 되어 대미지와 골드가 두 배가 된다.

진입은 따로 없다. `GameScene`의 HUD 아래 `UI_FeverGauge`가 늘 떠 있고, 카피바라를 누르는 것만으로 모인다.

## 2. 규칙

| # | 규칙 |
| --- | --- |
| R1 | 손으로 누른 클릭(`ClickType.Manual`) 한 번에 게이지가 한 칸 찬다 |
| R2 | 오리의 자동 공격(`ClickType.Auto`)은 게이지를 채우지 않는다 |
| R3 | 30번을 채우면 그 자리에서 피버가 시작된다 |
| R4 | 피버를 켜는 30번째 클릭의 대미지는 **평소 대미지**다. 배수는 그다음 클릭부터 걸린다 |
| R5 | 피버 중에는 손 클릭도 오리 공격도 대미지가 2배이고, 그만큼 골드도 2배다 |
| R6 | 피버 중에는 눌러도 게이지가 더 차지 않는다 |
| R7 | 피버 중 게이지는 남은 시간의 비율로 줄어든다 |
| R8 | 10초가 지나면 피버가 끝나고 게이지는 0이 된다. 그다음 손 클릭부터 다시 모은다 |

### 상태와 파생 값

| 구분 | 값 | 설명 |
| --- | --- | --- |
| 상태 | `ChargedCount` | 모은 손 클릭 수. 0~30 |
| 상태 | `IsActive` | 피버 중인가 |
| 상태 | `RemainingSeconds` | 피버가 끝나기까지 남은 초 |
| 파생 | `DamageMultiplier` | 피버 중이면 2, 아니면 1 |
| 파생 | `GaugeRatio` | 피버 중이면 `RemainingSeconds / 10`, 아니면 `ChargedCount / 30` |
| 파생 | `PercentText` | 피버 중이면 `MAX!`, 아니면 `{비율}%`(내림) |

## 3. 기획 값

| 값 | 수치 |
| --- | --- |
| 필요한 손 클릭 수 | 30 |
| 피버 지속 시간 | 10초 |
| 대미지 배수 | 2배 |

에셋 자리는 `Assets/07_Data/FeverSpec.asset`(`FeverSpecSO`)다.

항목 검증 규칙: 필요한 클릭 수는 1 이상, 지속 시간은 0보다 큰 유한한 수, 대미지 배수는 1보다 큰 유한한 수여야 한다. 어기면 시작할 때 예외로 알린다. **[추천 확정]**

## 4. 저장

저장하지 않는다. 피버는 한 판 안에서만 이어지고 앱을 껐다 켜면 0부터 모은다. **[추천 확정]**

## 5. 화면

프리팹은 `Assets/02_Prefab/UI/UI_FeverGauge.prefab`이고 `GameScene`의 `--- UI ---/HUD` 아래, `Panel`과 `UI_AttendancePopup` 사이에 둔다. 맨 아래에 두면 출석 창 위로 게이지가 그려진다.

| 오브젝트 | 하는 일 |
| --- | --- |
| `Gauge/Fill` | 채우는 막대(`Image.fillAmount`). 그림은 평소 `Main_FeverGaugeFill`, 피버 중 `FeverGaugeFill_Fever` |
| `Gauge/Frame` | 테두리. 코드가 손대지 않는다 |
| `Gauge/Percent` | `0%`~`100%`, 피버 중에는 `MAX!` |
| `Gauge/Icon` | 불꽃 아이콘. 코드가 손대지 않는다 |
| `Banner` | 피버 중에만 켜는 띠. 자식 `Label`이 「FEVER MODE」다. 처음에는 꺼져 있다 |

| 상태 | `Fill` 그림 | `Fill` 비율 | `Percent` | `Banner` |
| --- | --- | --- | --- | --- |
| 모으는 중 | `Main_FeverGaugeFill` | 모은 수 / 30 | `{비율}%` | 꺼짐 |
| 피버 중 | `FeverGaugeFill_Fever` | 남은 초 / 10 | `MAX!` | 켜짐 |

갱신은 매니저의 변경 이벤트로만 한다. 화면은 `Update`에서 값을 읽지 않는다. **[추천 확정]**

이번에 넣지 않는 것: 피버 시작·종료 연출, 소리, 게이지가 찰 때의 애니메이션, 피버 남은 시간 숫자 표시.

## 6. 엣지 케이스

| 상황 | 처리 |
| --- | --- |
| 기획 값 에셋이 연결되지 않았다 | 시작할 때 예외로 알린다 |
| 기획 값이 규칙을 어겼다 | 시작할 때 예외로 알린다 |
| 피버 중 앱이 백그라운드로 갔다 | `Time.deltaTime`만 흐르므로 백그라운드에서는 줄지 않는다. 에디터에서는 확인하지 않는다 |
| 대미지가 0 이하 | `Capybara.Hit`이 그대로 아무것도 하지 않는다 |
| 피버 중 피버를 또 켜려 한다 | `TryCharge`가 `false`를 돌려주고 아무것도 바뀌지 않는다 |

## 7. 구조 (제안 초안)

```
Assets/01_Script/Outgame/Fever/
  3.Manager/FeverManager.cs
  4.Domain/Fever.cs
  4.Domain/IReadOnlyFever.cs
  4.Domain/FeverSpec.cs
  4.Domain/FeverSpecSO.cs
Assets/01_Script/UI/Fever/UI_FeverGauge.cs
```

저장이 없어 `5.Repository`는 만들지 않는다. 매니저 하나로 끝나므로 `2.UseCase`도 만들지 않는다.

## 8. 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 피버 모드 | Fever |
| 피버 게이지 | FeverGauge |
| 모은 클릭 수 | ChargedCount |
| 대미지 배수 | DamageMultiplier |
| 피버 기획 값 | FeverSpec |

## 9. 테스트 (제안)

EditMode에서 `Fever` 엔티티의 규칙을 본다. 손 클릭만 모이는 것, 30번째에 켜지는 것, 피버 중 더 모이지 않는 것, `Tick`으로 줄다 끝나면 0이 되는 것, 기획 값 검증이다.

## 10. 완료 기준

컴파일 오류 없음, `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn` 통과, EditMode 테스트 모두 통과, 세로 화면(1080×2400)에서 Play 확인.

## 11. 구현 때 확인할 것

`UI_FeverGauge` 프리팹의 자식 이름(`Gauge/Fill`, `Gauge/Percent`, `Banner`), 두 그림 에셋(`Main_FeverGaugeFill`, `FeverGaugeFill_Fever`), `ClickInfo`와 `ClickType`의 지금 모양.

## 12. 기술 결정 TODO

| # | 결정할 것 | 관련 위치 | 선택지 | 추천과 이유 |
| --- | --- | --- | --- | --- |
| T1 | 배수를 어디서 곱하는가 | 2장 R5 | Capybara.Hit / Clicker와 AutoClicker 둘 다 / FeedbackContainer | `Capybara.Hit`. 대미지가 들어오는 유일한 문 이어서 두 입력에 한 번에 걸린다(`.claude/rules/ingame.md`) |
| T2 | 게이지를 채우라고 누가 말하는가 | 2장 R1·R2 | Capybara.Hit이 ClickType을 보고 / Clicker가 직접 | `Capybara.Hit`. 입력 클래스는 `ClickInfo`만 만들고 넘긴다는 규칙을 지킨다 |
| T3 | 시간을 누가 흘리는가 | 2장 R7·R8 | FeverManager.Update / 코루틴 / 엔티티가 스스로 | `FeverManager.Update`가 `Tick(Time.deltaTime)`을 부른다. 엔티티는 Unity를 모른다 |
| T4 | 화면을 언제 다시 그리는가 | 5장 | 변경 이벤트 / UI의 Update | 변경 이벤트. 출석과 같은 방식이고 Update 감시를 늘리지 않는다 |
| T5 | 기획 값 검증을 어디에 두는가 | 3장 | Fever 생성자 / FeverSpecSO | `Fever` 생성자. 엔티티가 자기 규칙을 지킨다 |
| T6 | 전체 구조와 파일·폴더·이름 | 7장 | — | 7장 초안대로 |
