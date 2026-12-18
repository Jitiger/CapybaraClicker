using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions;
using Supabase.Gotrue.SignUp;
using UnityEngine;
using SupabaseClient = Supabase.Client;

// 가입과 로그인을 Supabase의 Auth(GoTrue)에 맡기는 인증 서비스. IAuthService의 Supabase 구현이다.
public class SupabaseAuthService : IAuthService
{
    public async Task<AuthResult> RegisterAsync(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        try
        {
            // 1. 클라이언트를 준비하고 Supabase에 가입을 맡긴다.
            SupabaseClient client = await SupabaseClientProvider.PrepareAsync();
            SignUpState state = await client.Auth.SignUpAsync(Constants.SignUpType.Email, account.Email, account.Password);

            // 2. 사용자조차 돌아오지 않으면 이유를 알 수 없는 실패로 본다.
            if (state?.User == null)
            {
                Debug.LogWarning("Supabase가 가입에 빈 답을 돌려주었습니다.");
                return new AuthResult(false, null);
            }

            // 3. 세션이 함께 왔으면 가입과 로그인이 한 번에 끝난 것이다. 이메일 인증을 꺼 두었을 때 이렇게 온다.
            if (!string.IsNullOrEmpty(state.Session?.AccessToken))
            {
                return new AuthResult(true, null, state.User.Email ?? account.Email, state.User.Id);
            }

            // 4. 이미 가입된 이메일이면 Supabase가 이메일을 숨기려고 신원이 빈 사용자를 세션 없이 돌려준다.
            //    처음 쓰는 이메일에는 신원이 하나 담겨 오므로, 이것으로 둘을 가린다.
            if (state.User.Identities == null || state.User.Identities.Count == 0)
            {
                return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
            }

            // 5. 처음 쓰는 이메일인데 세션이 없으면, 메일로 온 링크를 눌러야 로그인할 수 있다.
            return new AuthResult(false, AuthFailReason.EmailNotConfirmed);
        }
        catch (GotrueException exception)
        {
            // 6. Supabase가 이유를 분명히 말해 주면 그대로 옮긴다.
            return new AuthResult(false, ToFailReason(exception, "가입"));
        }
        catch (InvalidOperationException exception)
        {
            // 7. 설정 에셋이 없거나 비어 있으면 연결조차 하지 못한다.
            Debug.LogWarning($"Supabase에 연결하지 못해 가입할 수 없습니다. {exception.Message}");
            return new AuthResult(false, null);
        }
    }

    public async Task<AuthResult> LogInAsync(Account account)
    {
        // 계정이 비어 있으면 처리할 수 없다.
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        try
        {
            // 1. 클라이언트를 준비하고 Supabase에 로그인을 맡긴다.
            SupabaseClient client = await SupabaseClientProvider.PrepareAsync();
            Session session = await client.Auth.SignInWithPassword(account.Email, account.Password);

            // 2. 세션이 왔으면 로그인에 성공한 것이다. 이메일과 식별자를 꺼내 담는다.
            if (!string.IsNullOrEmpty(session?.AccessToken))
            {
                return new AuthResult(true, null, session.User?.Email ?? account.Email, session.User?.Id);
            }

            // 3. 실패는 보통 예외로 오므로, 세션 없이 조용히 돌아온 답은 이유를 알 수 없는 실패로 본다.
            Debug.LogWarning("Supabase가 로그인에 세션 없는 답을 돌려주었습니다.");
            return new AuthResult(false, null);
        }
        catch (GotrueException exception)
        {
            // 4. Supabase가 이유를 분명히 말해 주면 그대로 옮긴다.
            return new AuthResult(false, ToFailReason(exception, "로그인"));
        }
        catch (InvalidOperationException exception)
        {
            // 5. 설정 에셋이 없거나 비어 있으면 연결조차 하지 못한다.
            Debug.LogWarning($"Supabase에 연결하지 못해 로그인할 수 없습니다. {exception.Message}");
            return new AuthResult(false, null);
        }
    }

    public void LogOut()
    {
        // 1. 클라이언트를 준비한 적이 없으면 로그인한 적도 없으므로 알릴 것이 없다.
        if (!SupabaseClientProvider.IsReady)
        {
            return;
        }

        // 2. Supabase에 로그아웃을 알려 들고 있던 토큰을 버리게 한다.
        //    화면을 막지 않도록 답은 기다리지 않는다. 실패하면 UniTask가 Console에 남긴다.
        SupabaseClientProvider.Instance.Auth.SignOut().AsUniTask().Forget();
    }

    // Supabase가 말한 실패 이유를 이 게임의 실패 이유로 옮긴다. 옮길 수 없으면 null을 돌려준다.
    private static AuthFailReason? ToFailReason(GotrueException exception, string work)
    {
        switch (exception.Reason)
        {
            // 이미 가입된 이메일이다. 이메일 숨김을 꺼 두었을 때 이렇게 온다.
            case FailureHint.Reason.UserAlreadyRegistered:
                return AuthFailReason.EmailAlreadyExists;

            // 가입은 되었지만 메일로 온 링크를 아직 누르지 않았다.
            case FailureHint.Reason.UserEmailNotConfirmed:
                return AuthFailReason.EmailNotConfirmed;

            // Supabase는 없는 이메일과 틀린 비밀번호를 가리지 않고 같은 답을 준다.
            // 로그인은 가입이 「이미 있는 이메일」로 막힌 뒤에 불리므로, 이메일은 있는 것으로 보고 비밀번호가 틀렸다고 알린다.
            case FailureHint.Reason.UserBadLogin:
            case FailureHint.Reason.UserBadPassword:
                return AuthFailReason.WrongPassword;

            // 그 밖의 답은 이유를 알 수 없는 실패로 본다. 인터넷이 끊겼으면 Offline이나 NetworkError로 온다.
            default:
                Debug.LogWarning($"Supabase가 {work}을 처리하지 못했습니다: {exception.Reason} ({exception.StatusCode}) {exception.Message}");
                return null;
        }
    }
}
