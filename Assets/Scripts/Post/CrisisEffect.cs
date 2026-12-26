using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Photon.Pun;
using DG.Tweening;

[RequireComponent(typeof(AudioSource))]
public class CrisisEffect : MonoBehaviourPun
{
    [SerializeField] private Volume _volume;
    [SerializeField] private AdvantageousEffect _advantageEffect;
    [SerializeField] private int _crisisHP = 200;
    [SerializeField] private float _intensity = 0.35f;  // 基本の濃さ
    [SerializeField] private float _pulse = 0.1f;       // 点滅の幅
    [SerializeField] private float _fadeSpeed = 1f;     // 切り替わる速さ
    [SerializeField] private float _smoothness = 0.585f;
    [SerializeField] private AudioClip _clip;
    [SerializeField] private AudioSource _bgmSource;
    private AudioSource source;
    public static bool IsUsingPost;

    private Vignette _vignette;

    private void Awake()
    {
        if (!_volume.profile.TryGet(out _vignette))
        {
            return;
        }

        _vignette.intensity.Override(0f);

        source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        float target = 0f;

        if (InGameManager.Instance.PlayerData.HP <= _crisisHP)
        {
            IsUsingPost = true;

            if(!source.isPlaying)
            {
                source.PlayOneShot(_clip);
                _bgmSource.DOPitch(1.25f, 1);
                source.loop = true;
            }

            _advantageEffect.SetAdvantage();
            _vignette.color.Override(Color.red);

            if (_vignette.smoothness.value < _smoothness)
            {
                _vignette.smoothness.value = _smoothness;
            }

            target = _intensity + Mathf.PingPong(Time.time * 0.3f, _pulse);
        }
        else
        {
            if (_vignette.smoothness.value > 0)
            {
                IsUsingPost = false;
                target = 0;

                if(source.isPlaying)
                {
                    source.loop = false;
                    _bgmSource.DOPitch(1, 0.5f);
                    source.Stop();
                }
            }
        }

        float current = _vignette.intensity.value;
        _vignette.intensity.Override(Mathf.MoveTowards(current, target, _fadeSpeed * Time.deltaTime));
    }
}
