using UnityEngine;

// 피버 기획 값을 담는 에셋. 값 검사는 Fever 생성자가 한다(ADR-6).
[CreateAssetMenu(fileName = "FeverSpec", menuName = "CapybaraClicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec = new FeverSpec();

    public FeverSpec Spec => _spec;
}
