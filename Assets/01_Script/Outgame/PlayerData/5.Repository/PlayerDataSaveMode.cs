// 바뀐 진행 데이터를 언제 서버에 보낼지 정하는 방식.
public enum PlayerDataSaveMode
{
    // 주기 저장: 일정 시간마다, 그사이에 바뀐 것이 있을 때만 보낸다.
    Periodic,

    // 디바운스: 마지막으로 바뀐 뒤 일정 시간이 지나면 보낸다. 계속 바뀌는 동안에는 보내지 않는다.
    Debounce,
}
