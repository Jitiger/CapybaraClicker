# CsvHelper

출석 보상표 CSV를 읽는 데 쓰는 외부 라이브러리.

- 버전: 33.1.0
- 받은 곳: https://www.nuget.org/packages/CsvHelper/33.1.0
- 문서: https://joshclose.github.io/CsvHelper/
- 라이선스: MS-PL 또는 Apache-2.0 (둘 중 고를 수 있다)

## 어느 빌드를 넣었나

NuGet 패키지 안의 `lib/netstandard2.1/CsvHelper.dll` 하나만 넣었다.

이 프로젝트의 Api Compatibility Level이 .NET Standard 2.1이고, CsvHelper의
netstandard2.1 빌드는 `Microsoft.CSharp` 말고는 기대는 것이 없다. 그 하나는
Unity가 이미 들고 있어서 DLL을 더 넣지 않아도 된다.

netstandard2.0 빌드는 `System.Memory`, `Microsoft.Bcl.AsyncInterfaces` 들을
더 넣어야 하고, 34 버전은 `System.Runtime.CompilerServices.Unsafe`를 따로
넣어야 해서 Unity 내장본과 부딪힐 수 있다. 그래서 둘 다 쓰지 않았다.

## 올릴 때

버전을 올리려면 같은 경로의 netstandard2.1 DLL로 바꾸고 이 글의 버전도 고친다.
