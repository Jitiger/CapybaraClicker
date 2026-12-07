// 업그레이드 레벨을 읽고 적는 저장 약속. 어디에 어떻게 저장하는지는 구현이 정한다.
public interface IUpgradeRepository
{
    // 이 종류의 레벨을 읽는다. 저장된 값이 없거나 읽을 수 없으면 0을 돌려준다.
    int LoadLevel(UpgradeType type);

    // 이 종류의 레벨을 적는다.
    void SaveLevel(UpgradeType type, int level);
}
