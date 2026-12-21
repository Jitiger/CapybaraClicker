using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase의 notices 표 한 행을 그대로 받는 DTO. 열 이름은 [Column]으로 표와 맞춘다.
[Table("notices")]
public class NoticeDTO : BaseModel
{
    // 공지 번호
    [PrimaryKey("id")]
    public long Id { get; set; }

    // 공지 종류. Notice, Event, Update 중 하나의 글자다.
    [Column("type")]
    public string Type { get; set; }

    // 공지 제목
    [Column("title")]
    public string Title { get; set; }

    // 공지 내용
    [Column("description")]
    public string Description { get; set; }
}
