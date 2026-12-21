using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

// Supabase의 notices 표에서 공지를 읽어 Notice로 바꿔 주는 저장소.
public class SupabaseNoticeRepository : INoticeRepository
{
    public async Task<IReadOnlyList<Notice>> LoadAllAsync(CancellationToken cancellationToken)
    {
        // 1. notices 표의 모든 행을 읽는다.
        List<NoticeDTO> rows = await SupabaseClientProvider.GetAllAsync<NoticeDTO>(cancellationToken);

        // 2. 행마다 Notice로 바꾼다. 번호 순서로 늘어놓고, 종류 글자를 모르거나 제목이 비면 그 행만 건너뛴다.
        List<Notice> notices = new List<Notice>();
        foreach (NoticeDTO row in rows.OrderBy(row => row.Id))
        {
            if (!Enum.TryParse(row.Type, out NoticeType type))
            {
                Debug.LogWarning($"알 수 없는 공지 종류라서 건너뜁니다: id={row.Id}, type={row.Type}");
                continue;
            }

            if (string.IsNullOrWhiteSpace(row.Title))
            {
                Debug.LogWarning($"제목이 빈 공지라서 건너뜁니다: id={row.Id}");
                continue;
            }

            notices.Add(new Notice(row.Id, type, row.Title, row.Description));
        }

        // 3. 바꾼 목록을 돌려준다.
        return notices;
    }
}
