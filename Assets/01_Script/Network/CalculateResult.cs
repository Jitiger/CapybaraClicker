using System;

// 서버가 돌려준 계산 결과 {"result":33}을 담는 클래스.
// JsonUtility는 프로퍼티가 아니라 공개 필드에만 값을 넣으므로 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class CalculateResult
{
    public float result;
}
