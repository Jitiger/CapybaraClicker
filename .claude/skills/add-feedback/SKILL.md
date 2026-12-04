---
name: add-feedback
description: 이 프로젝트에서 IFeedback을 구현하는 새 피드백 컴포넌트를 추가할 때 쓴다. 예를 들어 피드백 추가, 타격 시 화면 흔들기, 대미지 숫자 띄우기 요청에 사용한다.
---

# 피드백 추가

## 먼저 읽을 것

- 프로젝트 루트의 `CLAUDE.md`
- `Assets/01_Script/Ingame/Feedback/`의 `IFeedback.cs`, `FeedbackContainer.cs`와 비슷한 피드백 구현

## 작업 순서

1. `PlayFeedback`의 현재 매개변수와 새 연출에 필요한 참조·조절값을 확인한다.
2. `Capybara`, `FeedbackContainer`, `IFeedback`, `UpgradeManager` 또는 기존 피드백을 바꿔야 한다면, 파일을 만들기 전에 멈추고 이유를 알린다.
3. `Assets/01_Script/Ingame/Feedback/`에 새 C# 파일 하나만 만든다. 이름은 `<이름>Feedback.cs`로 한다.
4. `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`으로 서식 검사를 실행한다. Unity CLI에 연결돼 있으면 다시 컴파일하고 Console을 확인한다. 연결이 없으면 컴파일 미확인으로 보고한다.

## 구현 규칙

- `MonoBehaviour`와 `IFeedback`을 사용한다. `PlayFeedback`은 연출만 하고 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, `Capybara`, `UpgradeManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 적는다. 필요한 컴포넌트와 이 씬의 `Camera.main`처럼 고정된 참조는 `Awake`에서 한 번 찾는다.
- 같은 대상에 Tween을 다시 시작한다면 이전 Tween을 끊고 기준값에서 시작한다.
- 필수 Inspector 칸이 비어 있을 때 조용히 건너뛰지 않는다. 실제로 없어도 되는 장치나 참조는 필요에 맞게 처리한다.
- 자주 생기고 사라지는 오브젝트(대미지 숫자, 이펙트)는 `UnityEngine.Pool.ObjectPool`로 재사용한다.
- 씬과 프리팹은 건드리지 않는다. 붙이고 값을 연결하는 일은 사람이 한다.

## 보고할 것

- 새 C# 파일과 기존 코드·씬·프리팹의 변경 여부
- 서식 검사 결과와 Unity Console 확인 여부
- 붙일 오브젝트, Inspector에서 연결할 칸, Play에서 직접 확인할 동작
