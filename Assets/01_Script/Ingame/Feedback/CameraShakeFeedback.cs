using DG.Tweening;
using UnityEngine;

// 손으로 누르면 카메라를 잠깐 흔드는 피드백.
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private float _duration = 0.15f;
    [SerializeField] private float _strength = 0.12f;
    [SerializeField] private int _vibrato = 10;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 씬의 메인 카메라와 원래 위치를 기억해 둔다.
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError($"{nameof(CameraShakeFeedback)}: Main Camera를 찾지 못했습니다.", this);
            return;
        }

        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    private void OnDestroy()
    {
        // 남은 Tween을 끊는다.
        if (_cameraTransform != null)
        {
            _cameraTransform.DOKill();
        }
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 손으로 누른 클릭이 아니면 흔들지 않는다.
        if (clickInfo.ClickType != ClickType.Manual || _cameraTransform == null)
        {
            return;
        }

        // 이전 흔들기를 끊고 원래 위치에서 다시 흔든다.
        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;
        _cameraTransform.DOShakePosition(_duration, _strength, _vibrato);
    }
}
