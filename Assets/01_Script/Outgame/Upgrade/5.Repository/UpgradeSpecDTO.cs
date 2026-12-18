using System;
using System.Collections.Generic;

// 서버가 보내는 업그레이드 스펙 한 줄을 담는 DTO.
// JsonUtility는 필드 이름을 JSON 키와 글자까지 맞춰 값을 넣으므로, 서버의 snake_case 키를 public 필드 이름으로 그대로 쓴다.
[Serializable]
public class UpgradeSpecDTO
{
    // 업그레이드 종류. JsonUtility가 글자를 enum으로 바꾸지 못하므로 글자로 받는다. 예: "ClickFlat"
    public string type;

    // 화면에 보일 이름. 예: "귤 간식"
    public string display_name;

    // 효과 설명의 틀. {0} 자리에 효과 수치가 들어간다.
    public string description_format;

    // 값을 치르는 재화 종류. type과 같은 이유로 글자로 받는다. 예: "Gold", "Gem"
    public string cost_currency_type;

    // 1레벨 가격. Supabase의 float8은 C#의 double이다.
    public double base_cost;

    // 레벨이 하나 오를 때 가격에 곱하는 배율.
    public double cost_growth_rate;

    // 레벨 하나당 오르는 효과 수치.
    public double effect_per_level;

    // 올릴 수 있는 최대 레벨. Supabase의 int8이지만 최대 100이라 int로 충분하다.
    public int max_level;
}

// 서버가 {"specs": [...]}로 감싸 보내는 업그레이드 스펙 표 전체를 담는 DTO.
[Serializable]
public class UpgradeSpecTableDTO
{
    // 필드 이름이 서버가 감싼 키 specs와 같아야 목록이 들어온다.
    public List<UpgradeSpecDTO> specs;
}
