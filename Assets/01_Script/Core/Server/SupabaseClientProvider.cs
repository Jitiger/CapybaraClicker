using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;
using UnityEngine;

// Supabase 클라이언트를 한 번만 만들어 두고 필요한 곳에 내주는 정적 클래스.
// 게임 서버를 부르는 코드가 ServerApi를 거치듯, Supabase를 쓰는 코드는 모두 이곳을 거친다.
public static class SupabaseClientProvider
{
    // 만들어 둔 클라이언트. 아직 준비하지 않았으면 null이다.
    private static Client _instance;

    // 준비하는 동안 또 부르면 같은 작업을 함께 기다리도록 들고 있는 작업.
    private static Task<Client> _preparing;

    // 클라이언트를 바로 쓸 수 있으면 true다.
    public static bool IsReady => _instance != null;

    // 준비해 둔 클라이언트. 준비하기 전에 꺼내 쓰면 예외로 막는다.
    public static Client Instance
    {
        get
        {
            if (_instance == null)
            {
                throw new InvalidOperationException("Supabase 클라이언트가 아직 준비되지 않았습니다. 먼저 PrepareAsync를 부르세요.");
            }

            return _instance;
        }
    }

    // 설정 에셋을 읽어 클라이언트를 만들고 Supabase에 처음 연결한다. 여러 번 불러도 한 번만 만든다.
    public static Task<Client> PrepareAsync()
    {
        // 1. 이미 만들어 두었으면 그대로 내준다.
        if (_instance != null)
        {
            return Task.FromResult(_instance);
        }

        // 2. 누가 먼저 준비를 시작했으면 그 작업을 함께 기다린다. 가입과 진행 데이터가 동시에 부를 수 있다.
        if (_preparing != null)
        {
            return _preparing;
        }

        // 3. 준비를 시작하고 그 작업을 들고 있는다.
        _preparing = CreateAsync();
        return _preparing;
    }

    // T 표의 모든 행을 읽어 온다. 표 이름은 T에 붙인 [Table]로 정해진다.
    // 예: List<NoticeDTO> notices = await SupabaseClientProvider.GetAllAsync<NoticeDTO>(token);
    public static async Task<List<T>> GetAllAsync<T>(CancellationToken cancellationToken = default)
        where T : BaseModel, new()
    {
        // 1. 만들어 둔 클라이언트를 받는다. 처음이면 여기서 만든다.
        Client client = await PrepareAsync();

        // 2. T 표의 모든 행을 읽는다.
        var response = await client.From<T>().Get(cancellationToken);

        // 3. 읽은 행들을 돌려준다.
        return response.Models;
    }

    private static async Task<Client> CreateAsync()
    {
        try
        {
            // 1. Resources에 둔 설정 에셋을 읽는다. Resources.Load는 메인 스레드에서만 되므로 기다리기 전에 먼저 한다.
            SupabaseSettingsSO settings = Resources.Load<SupabaseSettingsSO>(SupabaseSettingsSO.ResourceName);
            if (settings == null)
            {
                throw new InvalidOperationException($"Assets/Resources/{SupabaseSettingsSO.ResourceName}.asset을 찾지 못했습니다.");
            }

            // 2. 주소나 키가 비어 있으면 연결할 수 없다.
            if (!settings.IsFilled)
            {
                throw new InvalidOperationException($"{SupabaseSettingsSO.ResourceName}.asset의 Url이나 Anon Key가 비어 있습니다.");
            }

            // 3. 토큰은 만료 전에 알아서 새로 받게 하고, 쓰지 않는 Realtime 소켓은 열지 않는다.
            SupabaseOptions options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = false,
            };

            // 4. 클라이언트를 만들고 Supabase에 처음 연결한다.
            Client client = new Client(settings.Url, settings.AnonKey, options);
            await client.InitializeAsync();

            // 5. 다음부터는 바로 내줄 수 있게 들고 있는다.
            _instance = client;
            return client;
        }
        catch
        {
            // 실패했으면 들고 있던 작업을 비워 다음에 다시 해 볼 수 있게 한다.
            _preparing = null;
            throw;
        }
    }
}
