using System;
using System.Collections.Generic;

// 서버가 보낸 출석 보상 한 줄을 담는 DTO.
// JsonUtility는 프로퍼티가 아니라 공개 필드에만 값을 넣으므로, 여기서는 필드 이름을 JSON 키와 같게 짓는다.
[Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public int amount;
}

// 서버가 보낸 출석 보상표 전체를 담는 DTO.
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;
}
