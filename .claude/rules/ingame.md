---
paths:
  - "Assets/01_Script/Ingame/**/*.cs"
---

# 인게임 구조

- 대미지는 모두 `Capybara.Hit(ClickInfo)` 한 곳으로 들어간다. 입력을 받는 클래스는 `ClickInfo`를 만들어 `Hit`에 넘기기만 하고, 골드를 직접 바꾸거나 연출을 직접 부르지 않는다.
- 클릭 파워와 자동 파워는 `UpgradeManager`에서 읽기만 한다. 인게임 코드는 업그레이드 레벨을 바꾸지 않는다.
- 골드는 `Capybara.Hit`에서만 `CurrencyManager`에 더한다. 재화를 다루는 규칙은 `.claude/rules/outgame.md`를 따른다.
- 새 연출을 추가할 때는 `IFeedback` 구현 컴포넌트를 더하고 `Capybara`, `FeedbackContainer`, `IFeedback`을 고치지 않는다. 순서는 `add-feedback` Skill을 따른다.
- 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.
- 포인터 입력을 월드로 바꿔 쓰는 클래스는 누른 자리가 UI 위인지 `EventSystem.current.IsPointerOverGameObject()`로 먼저 보고, UI 위면 아무것도 하지 않는다. 창을 띄워 둔 채 뒤의 오브젝트가 맞는 일을 막는다.
