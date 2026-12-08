using System;

// 기기 시계에서 오늘 날짜를 읽는 구현. 순수 .NET 코드라 Domain에 둔다(ADR-1).
public class DeviceDateProvider : IDateProvider
{
    // 기기 시계의 날짜만 돌려준다. 시각은 쓰지 않는다.
    public DateTime Today => DateTime.Now.Date;
}
