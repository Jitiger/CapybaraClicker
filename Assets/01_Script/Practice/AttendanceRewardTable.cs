using System;
using System.Collections.Generic;

// 게임 코드에 같은 이름의 AttendanceReward가 이미 있어 연습용은 Practice 안에 둔다.
// JsonUtility는 클래스 이름이 아니라 필드 이름으로 값을 넣으므로, 교안의 필드 이름은 그대로 둔다.
namespace Practice
{
    // 출석 보상 하나. 필드 이름을 JSON 키와 같게 짓는다
    [Serializable]
    public class AttendanceReward
    {
        public int day;
        public string type;
        public int amount;
    }

    // 출석 보상표 전체. 서버가 보낸 목록을 {"rewards": [...]}로 감싸 이 클래스로 읽는다
    [Serializable]
    public class AttendanceRewardTable
    {
        public List<AttendanceReward> rewards;
    }
}
