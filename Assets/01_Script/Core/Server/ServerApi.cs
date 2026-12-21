using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 서버에 요청을 보내고 응답을 돌려주는 정적 클래스. 서버를 부르는 코드는 모두 이곳을 거친다
public static class ServerApi
{
    // 배포한 게임 서버(Render) 주소. 끝에 /를 붙이지 않는다. 내 컴퓨터의 서버로 실습할 때만 http://127.0.0.1:8000으로 되돌린다
    private const string BaseUrl = "https://capybara-server-ttzs.onrender.com";

    // GetAsync("/tables/attendance_reward")
    // GetAsync("/calculate/add?number1=1&number2=2")
    public static async UniTask<ServerResponse> GetAsync(string path, string token = null)
    {
        // 주소로 GET 요청을 만든다. using이 끝나면 요청이 잡고 있던 메모리를 돌려준다
        using (UnityWebRequest request = UnityWebRequest.Get(BaseUrl + path))
        {
            // 로그인해서 받은 토큰이 있으면 「내가 누구인지」를 헤더에 실어 보낸다
            SetAuthorization(request, token);

            try
            {
                // 요청을 보내고 답이 올 때까지 기다린다. 그동안 게임은 멈추지 않는다
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException exception)
            {
                // UniTask는 404 같은 오류 응답을 받으면 예외를 던진다.
                // 400·401처럼 뜻이 있는 답도 있으므로 오류가 아니라 경고로 남기고, 판단은 부른 쪽에 맡긴다
                Debug.LogWarning($"서버가 요청을 처리하지 못했습니다: {path}, {exception.Error}");
            }

            // 성공이든 실패든 상태 코드와 본문을 돌려준다. 서버에 닿지 못했으면 상태 코드가 0이다
            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    // GetAsync("/calculate/add", parameters) → /calculate/add?number1=1&number2=2
    public static UniTask<ServerResponse> GetAsync(string path, Dictionary<string, string> parameters)
    {
        foreach (KeyValuePair<string, string> pair in parameters)
        {
            // 첫 값 앞에는 ?를 붙이고, 그다음부터는 &로 잇는다
            string separator = path.Contains("?") ? "&" : "?";
            string key = UnityWebRequest.EscapeURL(pair.Key);
            string value = UnityWebRequest.EscapeURL(pair.Value);
            path += $"{separator}{key}={value}";
        }

        // 완성한 주소로 위의 GetAsync를 호출한다
        return GetAsync(path);
    }

    // JSON 본문을 실어 POST 요청을 보내고, 답이 오면 상태 코드와 본문을 돌려준다
    public static async UniTask<ServerResponse> PostAsync(string path, string json, string token = null)
    {
        // 셋째 값은 본문이 JSON이라는 표시다
        using (UnityWebRequest request = UnityWebRequest.Post(BaseUrl + path, json, "application/json"))
        {
            // 로그인해서 받은 토큰이 있으면 「내가 누구인지」를 헤더에 실어 보낸다
            SetAuthorization(request, token);

            try
            {
                // 요청을 보내고 답이 올 때까지 기다린다
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException exception)
            {
                // 위와 같다. 400·401처럼 뜻이 있는 답도 있으므로 경고로 남기고 판단은 부른 쪽에 맡긴다
                Debug.LogWarning($"서버가 요청을 처리하지 못했습니다: {path}, {exception.Error}");
            }

            // 성공이든 실패든 상태 코드와 본문을 돌려준다
            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    // 토큰이 있으면 Authorization 헤더에 「Bearer 토큰」 모양으로 담는다. 서버는 이 토큰으로 누구인지 알아낸다
    private static void SetAuthorization(UnityWebRequest request, string token)
    {
        // 로그인 전이거나 토큰이 필요 없는 요청이면 헤더를 붙이지 않는다
        if (string.IsNullOrEmpty(token))
        {
            return;
        }

        request.SetRequestHeader("Authorization", "Bearer " + token);
    }
}
