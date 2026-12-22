using Photon.Pun;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class AdvantageousEffect : MonoBehaviourPun
{
    [SerializeField]
    private Volume _volume;
    [SerializeField] private float _intensity = 0.35f;  // 基本の濃さ
    [SerializeField] private float _pulse = 0.1f;       // 点滅の幅
    [SerializeField] private float _fadeSpeed = 1f;     // 切り替わる速さ
    private Vignette _vignette;

    private void Awake()
    {
        if (!_volume.profile.TryGet(out _vignette))
        {
            return;
        }
    }

    public void SetAdvantage()
    {
        photonView.RPC(nameof(SetRPCtAdvantageEffect), RpcTarget.Others);
    }

    [PunRPC]
    void SetRPCtAdvantageEffect()
    {
        if (CrisisEffect.IsUsingPost) return;

        _vignette.color.Override(Color.gold);
        float target = _intensity + Mathf.PingPong(Time.time * 0.3f, _pulse);
        float current = _vignette.intensity.value;
        _vignette.intensity.Override(Mathf.MoveTowards(current, target, _fadeSpeed * Time.deltaTime));
    }
}
