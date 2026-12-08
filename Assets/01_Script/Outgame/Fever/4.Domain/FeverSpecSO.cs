using UnityEngine;

// 피버 기획 값을 담는 에셋. 읽기만 한다.
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec = new FeverSpec();

    public FeverSpec Spec => _spec;
}
