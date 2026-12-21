using System;

// 공지 한 건을 담는 값 객체. 번호, 종류, 제목, 내용을 가진다.
public readonly struct Notice
{
    // 공지를 가리는 번호
    public long Id { get; }

    // 공지의 종류. 화면은 이 값으로 태그를 고른다.
    public NoticeType Type { get; }

    // 목록과 상세 창에 보여 주는 제목
    public string Title { get; }

    // 상세 창에 보여 주는 내용
    public string Description { get; }

    public Notice(long id, NoticeType type, string title, string description)
    {
        // 1. 제목이 비어 있으면 목록에 보여 줄 수 없으므로 막는다.
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("공지 제목이 비어 있습니다.", nameof(title));
        }

        // 2. 값을 담는다. 내용은 비어 있어도 되므로 null만 빈 글자로 바꾼다.
        Id = id;
        Type = type;
        Title = title;
        Description = description ?? string.Empty;
    }
}
