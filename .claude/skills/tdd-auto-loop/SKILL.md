---
name: tdd-auto-loop
description: 이슈를 받아 시나리오·Red·Green·화면 연결·Play 확인·완료 조건 검증·Refactor·커밋까지 사람에게 묻지 않고 끝까지 돌릴 때 쓴다. `/tdd-auto-loop fever 1` 또는 `/tdd-auto-loop fever 1-3`처럼 기능 이름과 docs/features/{기능}/issues.md의 이슈 번호나 범위를 준다(기능 폴더가 하나뿐이면 번호만 줘도 된다). 단계마다 서브에이전트를 따로 띄우고 정해진 JSON만 받으며, 멈추는 조건에 걸리면 이유를 issue-{N}.md에 적고 끝낸다.
---

# 자율 TDD 루프 (tdd-auto-loop)

이슈 하나를 `test-scenarios` → `tdd-red` → `tdd-green` → 화면 연결 → Play 확인 → `ac-verifier` → `tdd-refactor` → 커밋 순서로 끝까지 돌린다. 사람에게 묻지 않는다. 멈출 조건에 걸리면 이유를 적고 끝낸다.

입력: `[기능] 이슈번호` (`$ARGUMENTS`). 이슈 번호는 하나(`1`)나 범위(`1-3`)다. 예: `/tdd-auto-loop fever 1-3`.

- `$ARGUMENTS`의 말이 둘이면 앞이 기능 이름, 뒤가 이슈 번호(범위)다.
- 기능 이름을 빼고 번호만 주면 `docs/features/`의 기능 폴더가 하나뿐일 때만 그 폴더를 쓰고, 여럿이면 어느 기능인지 알리고 멈춘다.
- **하위 Skill과 에이전트를 부를 때는 언제나 기능 이름을 함께 넘긴다.** `/test-scenarios {기능} {N}`, `/tdd-red {기능} {N}`, `/tdd-green {기능} {N}`, `/tdd-refactor {기능} {N}`, `ac-verifier`에는 기능 이름과 이슈 번호를 준다.
- 범위면 한 이슈씩 차례로 돌리고, 한 이슈가 STOP이면 거기서 멈추고 다음 이슈로 넘어가지 않는다.

## 지켜야 할 것

- **이 세션은 코드 본문을 보지 않는다.** `Assets/` 아래 C# 파일을 읽지 않는다. 코드는 서브에이전트만 보고, 이 세션은 서브에이전트가 돌려준 JSON만 읽는다. `issues.md`, `issue-{N}.md`, `prd.md`는 읽어도 된다.
- **단계마다 서브에이전트를 따로 띄운다.** Task 도구로 단계마다 새로 띄운다. 완료 조건 검증은 `ac-verifier` 에이전트로 하고, Green을 한 서브에이전트가 하지 않는다. 자기가 쓴 코드를 자기가 합격시키지 못하게 하려는 것이다.
- **사람에게 묻지 않는다.** 하위 Skill이 멈춰 승인을 기다리게 되어 있는 자리는 루프가 스스로 통과한다. 사람의 동의를 구하지 않는다.
- **추측하지 않는다.** 모호하면 채우지 말고 STOP이다.
- **테스트를 고치지 않는다.** 테스트를 고쳐야 통과하는 구현은 STOP이다.
- 요청에 없는 기능을 더하지 않는다(`CLAUDE.md`).

## 자율 모드 문구

모든 서브에이전트 요청 끝에 아래를 그대로 붙인다.

```txt
자율 모드다.
- 하위 Skill에서 사람 승인을 기다리라고 한 자리는 네가 스스로 통과한다.
- 묻지 마라. 모호하면 STOP, 추측 금지.
- 출력은 아래 JSON 한 블록만 쓴다. 그 밖의 글은 쓰지 않는다.
```

## 다시 하기

| 단계 | 다시 하기 |
| --- | --- |
| Green | 최대 3번. 3번째도 실패하면 STOP |
| 그 밖의 모든 단계 | JSON 모양이 틀리면 1번만 다시 한다. 또 틀리면 STOP |

## 보고

- 진행은 단계마다 한 줄로 쓴다: `[Red] OK (실패 6: not_implemented 6)`, `[Green] STOP(3번 실패)`.
- 단계마다 아래에 적어 둔 JSON 모양을 그대로 쓴다. 키를 더하거나 빼지 않는다.

## 0. 사전 점검

아래를 모두 확인한다. 하나라도 어긋나면 그 자리에서 멈추고 이유를 알린다(이슈 문서에 적을 것도 없다).

1. `docs/features/{기능}/issues.md`에 그 이슈 번호와 완료 조건이 있다.
2. `git status`에 커밋하지 않은 변경이 없다.
3. Unity 에디터가 열려 있고 `unity status`가 `ready`다.

## 1. 시나리오 (`test-scenarios`)

서브에이전트에 `test-scenarios` Skill을 이슈 번호로 따르게 한다. 두 번의 승인은 스스로 통과한다.

```json
{
  "step": "scenarios",
  "issue": 2,
  "status": "OK",
  "scenario_count": 8,
  "already_working": ["받은 칸 수 % 7 + 1 규칙은 이슈 2에서 들어갔다"],
  "play_conditions": 3,
  "file": "docs/features/attendance/issue-2.md",
  "stop_reason": null
}
```

- `already_working`에는 **지금 코드로 이미 되는 일**을 적는다. Red에서 처음부터 통과해도 되는 테스트의 목록이다.
- **STOP**: `scenario_count`가 5보다 적다. 이슈의 EditMode 완료 조건 가운데 시나리오가 없는 것이 있다.
- EditMode 완료 조건이 하나도 없는 이슈는 `status`를 `SKIP_TDD`로 받고 2·3단계를 건너뛰어 4단계로 간다.

## 2. Red (`tdd-red`)

서브에이전트에 `tdd-red` Skill을 따르게 한다. 실패 이유를 세 갈래로 세게 한다.

| 이유 | 뜻 | 정상인가 |
| --- | --- | --- |
| `not_implemented` | 구현이 없어서 실패한다(stub의 `NotImplementedException`, 없는 멤버) | 정상 |
| `behavior_missing` | 있는 코드가 아직 그 일을 하지 않아서 실패한다 | 정상 |
| `other` | 컴파일 오류, 테스트 준비 코드의 예외, 잘못된 Assert | **STOP** |

```json
{
  "step": "red",
  "issue": 2,
  "status": "OK",
  "new_tests": 8,
  "failed": { "not_implemented": 6, "behavior_missing": 2, "other": 0 },
  "passed_from_start": ["Attendance_받은_칸이_7이면_다음은_1이다"],
  "test_files": [
    { "path": "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs", "hash": "a1b2c3d4" }
  ],
  "stop_reason": null
}
```

- **테스트 지문**: Red가 끝나면 테스트 파일마다 `git hash-object <파일>`로 지문을 구해 `test_files`에 적는다. Green이 테스트를 고쳤는지 말이 아니라 파일로 확인하려는 것이다.
- **STOP**: `failed.other`가 1 이상이다. `passed_from_start`에 1단계의 `already_working`으로 설명되지 않는 테스트가 있다.

## 3. Green (`tdd-green`)

서브에이전트에 `tdd-green` Skill을 따르게 한다. 실패하면 실패한 테스트 이름과 메시지를 붙여 다시 띄운다. 최대 3번이다.

```json
{
  "step": "green",
  "issue": 2,
  "status": "OK",
  "attempt": 1,
  "tests": { "total": 68, "passed": 68, "failed": 0 },
  "changed_files": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs"],
  "test_files": [
    { "path": "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs", "hash": "a1b2c3d4" }
  ],
  "stop_reason": null
}
```

- Green이 끝날 때마다 `test_files`의 지문을 2단계 값과 견준다. **하나라도 다르면 STOP**이다. 서브에이전트가 「테스트는 고치지 않았다」고 답해도 지문으로 확인한다.
- **STOP**: 3번째도 `failed`가 0이 아니다. 테스트 파일 지문이 달라졌다. `changed_files`에 이번 이슈와 상관없는 파일이 있다.

## 4. 화면 연결

Green이 만든 코드를 씬과 프리팹에 잇는다. 서브에이전트에 아래를 맡긴다.

1. `issue-{N}.md`의 「Play로 확인」 조건을 읽고 필요한 연결을 정한다. 버튼의 `onClick`, 비어 있는 Inspector 칸, 아직 붙이지 않은 컴포넌트까지 한다.
2. 칸은 `unity command component set_field`로 채운다. 코드로 UI를 새로 만들지 않는다(`CLAUDE.md`).
3. 채운 칸은 `unity command component get_fields`로 **다시 읽어** 비어 있지 않은지 본다.
4. 씬은 `unity command scene save`, 프리팹은 `unity command prefab save_contents`로 저장한다.

```json
{
  "step": "wire",
  "issue": 2,
  "status": "OK",
  "fields": [
    { "object": "/--- UI ---/HUD/UI_AttendancePopup", "component": "UI_AttendancePopup", "field": "_claimButton", "filled": true }
  ],
  "saved": { "scenes": ["Assets/00_Scene/GameScene.unity"], "prefabs": [] },
  "stop_reason": null
}
```

- **STOP**: 다시 읽은 칸 가운데 `filled`가 `false`인 것이 있다. 저장이 실패했다.

## 5. Play 확인

`issue-{N}.md`의 「Play로 확인」 완료 조건마다 볼 순서를 정하고 차례로 본다.

1. 날짜나 저장값이 필요한 조건은 **기기 시계를 바꾸지 않는다.** Play를 켜기 전에 `unity command script eval`로 PlayerPrefs의 저장 날짜를 당겨 둔다.
2. `unity command editor.playmode start`로 Play를 켠다. `LoginScene`에서 시작하면 시험 계정으로 로그인하는 것부터 한다.
3. 버튼은 `unity command script eval`로 `onClick`을 불러 누른다. 화면의 글과 값도 `script eval`로 읽는다.
4. 조건마다 `unity command console get`으로 오류와 경고를 읽는다.
5. 조건마다 `unity command capture game_view`로 Game 화면을 `docs/features/{기능}/play/issue-{N}-{조건 번호}.png`에 남긴다.
6. 끝나면 `unity command editor.playmode stop`으로 Play를 끈다. STOP으로 끝낼 때도 끈다.

```json
{
  "step": "play",
  "issue": 2,
  "status": "OK",
  "conditions": [
    {
      "no": 1,
      "given_when_then": "Given 오늘 받지 않았을 때, When 보상 수령을 누르면, Then 골드가 100 는다",
      "observed": "골드 409 → 509, 1일차에 체크, 버튼 꺼짐",
      "result": "OK",
      "console_errors": 0,
      "capture": "docs/features/attendance/play/issue-2-1.png"
    }
  ],
  "stop_reason": null
}
```

- **STOP**: `console_errors`가 1 이상인 조건이 있다. 기대한 값이 나오지 않은 조건이 있다. Play가 켜지지 않는다.

## 6. 완료 조건 검증 (`ac-verifier`)

`ac-verifier` 에이전트를 **새 서브에이전트로** 띄운다. 3단계를 한 서브에이전트에 이어서 맡기지 않는다. 이슈 번호와 `issue-{N}.md`, `issues.md`를 준다.

```json
{
  "step": "verify",
  "issue": 2,
  "status": "OK",
  "editmode": { "ok": 6, "weak": 0, "missing": 0 },
  "play": { "has_code": 3, "missing": 0, "editor_dependent": 0 },
  "missing_items": [],
  "suggested_scenarios": [],
  "stop_reason": null
}
```

- `missing`이 1 이상이면 **STOP**이다. `missing_items`에 어떤 완료 조건이 왜 비었는지 적는다.
- `suggested_scenarios`가 있고 `missing`이 0이면 그대로 두고 `issue-{N}.md`에 적어만 둔다. 루프가 스스로 테스트를 더하지 않는다.

## 7. Refactor (`tdd-refactor`)

서브에이전트에 `tdd-refactor` Skill을 따르게 한다. 고칠 목록의 승인은 스스로 통과한다. 고친 뒤 EditMode 테스트를 모두 돌린다.

```json
{
  "step": "refactor",
  "issue": 2,
  "status": "OK",
  "fixed": ["중복된 날짜 비교를 IsClaimedOn 하나로 모았다"],
  "not_fixed": ["UI_AttendancePopup의 구독 자리는 동작이 바뀌어 손대지 않았다"],
  "tests": { "total": 68, "passed": 68, "failed": 0 },
  "stop_reason": null
}
```

- **STOP**: 고친 뒤 `failed`가 0이 아니다. 되돌려도 통과하지 않는다.

## 8. 커밋

이번 이슈의 파일만 `git add`한다. 코드, 테스트, 씬, 프리팹, 기획 값 에셋, `issue-{N}.md`, Play 확인 캡처다.

- 씬을 저장할 때 함께 바뀌는 글꼴 에셋(`Assets/06_Font/LilitaOne SDF.asset`, `Assets/06_Font/ONE-Mobile-POP SDF.asset`)은 **넣지 않는다.**
- 메시지는 `feat: 출석 이슈 {N} {이슈 제목}` 꼴로 쓴다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`과 커밋 메시지 검사는 `.husky` 훅이 돌린다. 훅이 막으면 고치고 다시 커밋한다. 훅을 건너뛰지 않는다.

```json
{
  "step": "commit",
  "issue": 2,
  "status": "OK",
  "sha": "4e15765",
  "files": 7,
  "stop_reason": null
}
```

## STOP 처리

어느 단계든 STOP이면 아래를 하고 **그 이슈에서 끝낸다.** 사람에게 묻지 않는다.

1. Play가 켜져 있으면 끈다.
2. `docs/features/{기능}/issue-{N}.md` 끝에 아래 절을 더한다.

```markdown
## 자율 루프 STOP

- 단계: Green (3번 실패)
- 이유: AttendanceTests.일곱_칸을_어제_받았으면_... 이 3번째도 실패했다. 기대 1, 실제 0.
- 그때까지 한 것: 시나리오 8개, Red 통과, Green 3회 시도
- 사람이 정할 것: 새 바퀴의 체크를 저장할지 보여 주기만 할지
```

3. 범위로 받았어도 다음 이슈로 넘어가지 않는다.
4. 커밋하지 않는다. 바꾼 파일은 그대로 둔다.

## 끝날 때

이슈마다 아래를 남긴다.

1. 단계별 결과 표

   | 단계 | 결과 | 한 줄 |
   | --- | --- | --- |
   | 시나리오 | OK | 8개 (정상 4 · 경계 2 · 예외 2) |
   | Red | OK | 새 테스트 8개, not_implemented 6 · behavior_missing 2 |
   | … | | |

2. Play 확인에서 본 것: 조건마다 결과와 캡처 경로
3. 사람이 Play로 직접 눌러 볼 목록(루프는 코드로 눌렀으므로 사람이 눌러야 드러나는 곳)
