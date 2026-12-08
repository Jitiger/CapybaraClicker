// 출석 기록을 읽고 적는 저장 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IAttendanceRepository
{
    // 저장된 기록을 읽는다. 저장된 값이 없거나 읽을 수 없으면 빈 기록을 돌려준다.
    AttendanceRecord Load();

    // 기록 한 줄을 적는다.
    void Save(AttendanceRecord record);
}
