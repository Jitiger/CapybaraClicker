using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 API 서버에 요청을 보내고 응답(ServerResponse)을 돌려주는 클래스
public static class ServerApi
{
    // 내 컴퓨터에서 켠 게임 서버의 주소. 경로가 "/"로 시작하므로 끝에 "/"를 붙이지 않는다
    private const string BaseUrl = "http://127.0.0.1:8000";

    public static async Task<ServerResponse> Get(string path)
    {
        // 1. 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // 2. GET 요청을 만든다.
        using UnityWebRequest request = UnityWebRequest.Get(finalUrl);

        // 3. 요청을 보내고 응답이 올 때까지 기다린다. 기다리는 동안 화면은 멈추지 않는다.
        await request.SendWebRequest();

        // 4. 상태 코드와 본문을 담아 돌려준다.
        return new ServerResponse(request.responseCode, request.downloadHandler.text);
    }
}
