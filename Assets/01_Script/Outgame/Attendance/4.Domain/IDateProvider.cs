using System;

// 오늘 날짜를 알려 주는 약속. 나중에 서버가 날짜를 판정하게 바꿀 때 이 구현만 갈아 끼운다.
public interface IDateProvider
{
    // 시각을 뺀 오늘 날짜.
    DateTime Today { get; }
}
