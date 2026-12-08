using Photon.Pun;
using UnityEngine;
using Image = UnityEngine.UI.Image;

[RequireComponent(typeof(PhotonView))]
public class MagicCircleCooldown : MonoBehaviourPun
{
    [SerializeField] private PlayerType _type;
    [SerializeField] private AudioClip _clip;

    private Image _magic;
    private bool _isPlaySE;

    private const float Duration = 5f;

    private void Awake()
    {
        _magic = GetComponent<Image>();
    }

    private void Update()
    {
        if (PhotonNetwork.LocalPlayer.ActorNumber - 1 != (int)_type) return;

        float cooldown = InGameManager.Instance.PlayerData.EXCoolTime;

        if (cooldown > 0)
        {
            _isPlaySE = false;

            float progress = 1f - cooldown / Duration;
            _magic.fillAmount = Mathf.Clamp01(progress);
        }
        else
        {
            if (!_isPlaySE)
            {
                AudioManager.Instance.PlaySE(_clip);
                _isPlaySE = true;
            }

            _magic.fillAmount = 1f;
        }
    }
}
