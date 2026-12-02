using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 Console에 로그를 남긴다.
public class Capybara : MonoBehaviour
{
    public void Hit(double damage)
    {
        // 맞았다는 로그와 대미지를 Console에 출력한다.
        Debug.Log($"카피바라를 때렸다! 대미지: {damage}");
    }
}
