using System.Threading.Tasks;

// 재화 잔액과 업그레이드 레벨을 한 덩어리로 들고 저장하는 저장소의 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
// 두 저장 약속을 함께 물려받아, 재화 매니저와 업그레이드 매니저가 같은 저장소 하나를 쓰게 한다.
public interface IPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    // 저장해 둔 진행 데이터를 통째로 받아 들고 있는다. 끝내 받지 못하면 예외를 던진다.
    Task LoadAsync();

    // 매니저가 프레임마다 부른다. 저장할 때가 되었는지 보고, 때가 되면 저장한다.
    void Tick(float deltaTime);
}
