using UnityEngine;
using UnityEngine.Audio;
using Slider = UnityEngine.UI.Slider;

public class AudioVolume : MonoBehaviour
{
    [SerializeField]
    private AudioMixer mixer;
    [SerializeField]
    private Slider masterSlider;
    [SerializeField]
    private Slider bgmSlider;
    [SerializeField]
    private Slider seSlider;
    [SerializeField]
    private Slider voiceSlider;
    [SerializeField]
    private GameObject options;
    [SerializeField]
    private AudioSource BGM;

    void Start()
    {
        Setup(masterSlider, "MasterVolume");
        Setup(bgmSlider, "BGMVolume");
        Setup(seSlider, "SEVolume");
        Setup(voiceSlider, "VoiceVolume");
        options.SetActive(false);

        BGM.Play();
    }

    public void ReSet()
    {
        PlayerPrefs.DeleteAll();
    }

    void Setup(Slider slider, string param)
    {
        float v = PlayerPrefs.GetFloat(param, 0.5f);
        slider.value = v;
        SetVolume(param, v);

        slider.onValueChanged.AddListener(value =>
        {
            SetVolume(param, value);
            PlayerPrefs.SetFloat(param, value);
        });
    }

    void SetVolume(string param, float value)
    {
        mixer.SetFloat(param, Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f);
    }
}
