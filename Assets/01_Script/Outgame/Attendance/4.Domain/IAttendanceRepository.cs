// 출석 상태를 저장하고 불러오는 약속. 서버 저장으로 옮길 때는 이 구현만 바꾼다.
public interface IAttendanceRepository
{
    // 저장된 출석을 불러온다. 값이 없거나 깨졌으면 처음 출석 상태를 돌려준다.
    Attendance Load();

    // 받은 칸 수와 마지막 수령 날짜를 함께 저장한다.
    void Save(IReadOnlyAttendance attendance);
}
