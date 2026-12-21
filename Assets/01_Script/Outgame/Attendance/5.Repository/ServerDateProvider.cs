using System;

// 게임 서버가 알려 준 시각으로 오늘 날짜를 읽는 구현. 기기 날짜를 바꿔도 결과는 서버가 정한다.
public class ServerDateProvider : IDateProvider
{
    // 서버 시각의 날짜만 돌려준다. 서버 시각을 받기 전에는 쓰지 않는다.
    public DateTime Today => ServerClock.Today;
}
