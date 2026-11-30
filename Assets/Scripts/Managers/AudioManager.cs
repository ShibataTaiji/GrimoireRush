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

    [SerializeField]
    private AudioSource _seSource;

    public void PlaySE(AudioClip clip)
    {
        if (_seSource.isPlaying)
        {
            _seSource.Stop();
        }

        _seSource.PlayOneShot(clip);
    }
}
