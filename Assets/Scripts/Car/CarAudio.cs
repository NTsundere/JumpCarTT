using UnityEngine;

public class CarAudio : MonoBehaviour
{
    [SerializeField] private AudioClip[] _audioClips;
    
    private AudioSource _audioSource;

    public AudioClip[] AudioClips => _audioClips;
    
    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void Play(AudioClip audioClip)
    {
        _audioSource.PlayOneShot(audioClip);
    }
}