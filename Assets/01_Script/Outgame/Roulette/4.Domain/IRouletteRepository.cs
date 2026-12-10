// 룰렛 상태를 저장하고 불러오는 약속. 서버 저장으로 옮길 때는 이 구현만 바꾼다(ADR-11).
public interface IRouletteRepository
{
    // 저장된 룰렛을 불러온다. 값이 없거나 깨졌으면 한 번도 돌리지 않은 상태를 돌려준다.
    Roulette Load();

    // 돌린 횟수와 마지막으로 돌린 날짜를 함께 저장한다.
    void Save(IReadOnlyRoulette roulette);
}
