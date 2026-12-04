---
name: add-repository
description: 이 프로젝트에서 값을 PlayerPrefs에 저장하는 저장소(Repository)를 새로 만들 때 쓴다. "이 값도 저장되게 해 줘", "껐다 켜도 남게 해 줘", "레벨 저장소 만들어 줘" 같은 요청에도 쓴다.
---

# 저장소 추가

## 먼저 읽을 것

- CLAUDE.md
- Assets/01_Script/Outgame/Currency/Domain/ICurrencyRepository.cs
- Assets/01_Script/Outgame/Currency/Repository/PlayerPrefsCurrencyRepository.cs
- Assets/01_Script/Outgame/Currency/Manager/CurrencyManager.cs

## 작업 순서

1. 저장할 값과, 그 값을 들고 있는 Manager를 확인한다.
2. 약속(`I<이름>Repository`)의 메서드와 매개변수를 먼저 보고하고 승인을 받는다. 승인 전에는 파일을 만들지 않는다.
3. 약속에 PlayerPrefs나 키 같은 저장 방법이 들어가야 하는 요청이면 만들지 말고 멈춰서 이유를 보고한다.
4. 승인 뒤 약속은 그 기능 폴더의 `Domain`에, PlayerPrefs 구현(`PlayerPrefs<이름>Repository`)은 `Repository`에 만든다.
5. Manager에 연결하라는 요청이 있으면, 약속 타입의 필드로 들고 구현 클래스 이름은 그 필드를 만드는 한 줄에만 쓴다. 요청이 없으면 Manager를 고치지 않는다.
6. 다시 컴파일해 Console에 오류가 없는지 확인한다. CLAUDE.md의 `dotnet format` 검사도 통과시킨다.
7. 만든 파일과, Play Mode에서 껐다 켜며 확인할 것을 보고한다.

## 구현 규칙

- 약속에는 저장 방법(PlayerPrefs, 키, 글자 바꾸기)을 쓰지 않는다. 메서드 이름과 매개변수, 주석 모두 해당한다.
- 구현은 MonoBehaviour가 아닌 일반 클래스로 만든다.
- 키는 메서드 하나에서 만든다. 다른 메서드에서 키 글자를 직접 쓰지 않는다.
- 저장값이 없거나 읽을 수 없으면 정해 둔 기본값을 돌려준다. 기본값은 약속의 주석에도 적는다.
- 숫자를 글자로 바꿀 때는 기기 언어와 상관없이 같은 글자가 되게 한다(쓰기와 읽기 모두 같은 문화권 설정으로).
- 씬과 프리팹은 건드리지 않는다.
- 이 외의 코드 규칙(이름, 중괄호, private 표기, 한국어 주석)은 CLAUDE.md를 따른다.

## 확인 항목

- 약속에 저장 방법이 나오지 않는가
- Manager에 PlayerPrefs와 키가 나오지 않는가
- 저장값을 지운 뒤 처음 실행해도 기본값으로 시작하는가
- 껐다 켜서 값이 남는지 Unity에서 사람이 확인할 것을 따로 적었는가
