using UnityEngine;

// 맞으면 효과음을 음높이를 조금씩 바꿔 내는 피드백.
[RequireComponent(typeof(AudioSource))]
public class SoundFeedback : MonoBehaviour, IFeedback
{
    [SerializeField] private float _minPitch = 0.9f;
    [SerializeField] private float _maxPitch = 1.1f;

    private AudioSource _audioSource;

    private void Awake()
    {
        // 같은 오브젝트의 AudioSource를 담아 둔다.
        _audioSource = GetComponent<AudioSource>();
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 소리가 비어 있으면 알리고 끝낸다.
        if (_audioSource.clip == null)
        {
            Debug.LogError($"{nameof(SoundFeedback)}: AudioSource에 소리가 비어 있습니다.", this);
            return;
        }

        // 음높이를 조금 바꿔 같은 소리가 반복돼도 덜 질리게 한다.
        _audioSource.pitch = Random.Range(_minPitch, _maxPitch);
        _audioSource.PlayOneShot(_audioSource.clip);
    }
}
