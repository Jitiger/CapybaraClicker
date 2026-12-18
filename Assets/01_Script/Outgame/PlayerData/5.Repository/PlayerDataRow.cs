using System;
using System.Collections.Generic;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 player_data 표에서 한 플레이어의 진행 데이터를 담는 행.
// 열 이름은 표와 똑같아야 하므로 [Column]으로 못 박는다. 재화·업그레이드 종류는 글자 키로 담는다.
[Table("player_data")]
public class PlayerDataRow : BaseModel
{
    // 어느 플레이어의 행인지 가리키는 Supabase 사용자 식별자. 새로 넣을 때도 보내야 하므로 shouldInsert를 켠다.
    [PrimaryKey("user_id", true)]
    public string UserId { get; set; }

    // 재화 종류를 키로 잔액을 담는 jsonb 열. 예: {"Gold": 1500.5, "Gem": 15}
    [Column("currencies")]
    public Dictionary<string, double> Currencies { get; set; } = new Dictionary<string, double>();

    // 업그레이드 종류를 키로 레벨을 담는 jsonb 열. 예: {"ClickFlat": 3}
    [Column("upgrades")]
    public Dictionary<string, int> Upgrades { get; set; } = new Dictionary<string, int>();

    // 마지막으로 저장한 시각. 언제 저장되었는지 대시보드에서 보려고 둔다.
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}
