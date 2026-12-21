using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Supabase.Postgrest;
using Supabase.Postgrest.Responses;
using UnityEngine;

// Supabase의 notices 표에서 공지를 읽어 Notice로 바꿔 주는 저장소.
public class SupabaseNoticeRepository : INoticeRepository
{
    public async Task<IReadOnlyList<Notice>> LoadAllAsync(CancellationToken cancellationToken)
    {
        // 1. Supabase 클라이언트를 준비한다. 이미 준비했으면 바로 받는다.
        Supabase.Client client = await SupabaseClientProvider.PrepareAsync();

        // 2. notices 표의 모든 행을 번호 순서대로 읽는다.
        ModeledResponse<NoticeDTO> response = await client
            .From<NoticeDTO>()
            .Order(row => row.Id, Constants.Ordering.Ascending)
            .Get(cancellationToken);

        // 3. 행마다 Notice로 바꾼다. 종류 글자를 모르거나 제목이 비면 그 행만 건너뛴다.
        List<Notice> notices = new List<Notice>();
        foreach (NoticeDTO row in response.Models)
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

        // 4. 바꾼 목록을 돌려준다.
        return notices;
    }
}
