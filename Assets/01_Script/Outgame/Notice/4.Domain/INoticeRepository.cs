using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

// 공지 목록을 어딘가에서 읽어 오는 저장소 약속. 어디서 읽는지는 구현이 정한다.
public interface INoticeRepository
{
    // 모든 공지를 번호 순서대로 읽어 온다.
    Task<IReadOnlyList<Notice>> LoadAllAsync(CancellationToken cancellationToken);
}
