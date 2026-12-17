using System.Threading.Tasks;

// 인증 서비스로 가입과 로그인을 맡기고, 로그인한 계정의 이메일을 들고 있는 싱글톤 클래스.
public class AccountManager : SingletonBehaviour<AccountManager>
{
    // 가입과 로그인을 맡는 인증 서비스.
    private IAuthService _authService;

    // 로그인한 계정의 이메일. 로그인 전에는 null이다.
    public string Email { get; private set; }

    // 로그인할 때 서버가 준 열쇠. 뒤이은 요청의 Authorization 헤더에 넣는다. 로그인 전에는 null이다.
    public string AccessToken { get; private set; }

    public bool IsLoggedIn => Email != null;

    protected override void OnAwake()
    {
        // 씬이 바뀌어도 파괴되지 않게 한다.
        DontDestroyOnLoad(gameObject);

        // 인증 서비스를 만든다. 계정은 이 기기가 아니라 게임 서버가 들고 있다.
        _authService = new ServerAuthService();
    }

    public async Task<AuthResult> LogInAsync(Account account)
    {
        // 인증 서비스에 로그인을 맡기고 답이 올 때까지 기다린다.
        AuthResult result = await _authService.LogInAsync(account);

        // 성공하면 그 계정의 이메일과 토큰을 들고 있는다.
        if (result.IsSuccess)
        {
            Email = account.Email;
            AccessToken = result.AccessToken;
        }

        // 결과를 그대로 돌려준다.
        return result;
    }

    public async Task<AuthResult> RegisterAsync(Account account)
    {
        // 인증 서비스에 가입을 맡기고 답이 올 때까지 기다린다.
        AuthResult result = await _authService.RegisterAsync(account);

        // 성공하면 그 계정의 이메일과 토큰을 들고 있는다.
        if (result.IsSuccess)
        {
            Email = account.Email;
            AccessToken = result.AccessToken;
        }

        // 결과를 그대로 돌려준다.
        return result;
    }

    public void LogOut()
    {
        // 인증 서비스에 로그아웃을 맡긴다.
        _authService.LogOut();

        // 들고 있던 이메일과 토큰을 비운다.
        Email = null;
        AccessToken = null;
    }
}
