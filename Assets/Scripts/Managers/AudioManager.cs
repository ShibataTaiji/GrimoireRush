using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;

    public static AudioManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<AudioManager>();

                if (_instance == null)
                {
                    GameObject obj = new GameObject("AudioManager");
                    _instance = obj.AddComponent<AudioManager>();
                }
            }
            return _instance;
        }
    }
    public AudioSource Voice => _voiceSource;

    [SerializeField]
    private AudioSource _seSource;
    [SerializeField]
    private AudioSource _voiceSource;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    public void PlaySE(AudioClip clip)
    {
        if (_seSource.isPlaying)
        {
            _seSource.Stop();
        }

        _seSource.PlayOneShot(clip);
    }

    public void PlayVoice(AudioClip clip)
    {
        if (_voiceSource.isPlaying)
        {
            _voiceSource.Stop();
        }

        _voiceSource.PlayOneShot(clip);
    }
}
