using UnityEngine;

// Supabase 프로젝트의 주소와 공개 키를 담는 설정 에셋. Assets/Resources에 이 이름으로 한 장만 둔다.
[CreateAssetMenu(fileName = "SupabaseSettings", menuName = "CapybaraClicker/Supabase Settings")]
public class SupabaseSettingsSO : ScriptableObject
{
    // Resources에서 이 에셋을 찾을 때 쓰는 이름. 에셋 파일 이름과 같아야 한다.
    public const string ResourceName = "SupabaseSettings";

    // 프로젝트 주소. Supabase 대시보드의 Project Settings → Data API → Project URL에 있다.
    [SerializeField] private string _url;

    // 공개 키(anon, publishable). 클라이언트에 넣어도 되는 키이고, 실제 보호는 행 수준 보안(RLS)이 한다.
    // service_role 키는 RLS를 통과하므로 절대 여기에 넣지 않는다.
    [SerializeField] private string _anonKey;

    public string Url => _url;

    public string AnonKey => _anonKey;

    // 주소와 키가 모두 채워져 있으면 true다.
    public bool IsFilled => !string.IsNullOrWhiteSpace(_url) && !string.IsNullOrWhiteSpace(_anonKey);
}
