using System;

// 서버가 보낸 지금 시각. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class ServerTime
{
    public string now;
}
