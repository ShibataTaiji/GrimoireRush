using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Image = UnityEngine.UI.Image;

[RequireComponent(typeof(PhotonView))]
public class MagicCircleCooldown : MonoBehaviourPun
{
    [SerializeField] private PlayerType _type;
    [SerializeField] private AudioClip _clip;
    private AudioSource _source;
    private Image _magic;
    private bool _isPlaySE = true; 

    private void Awake()
    {
        _magic = GetComponent<Image>();
        _source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        Player owner = PhotonNetwork.CurrentRoom?.GetPlayer((int)_type + 1);
        if (owner == null) return;

        float cooldown = ExCooldownSync.GetRemaining(owner);

        if (cooldown > 0)
        {
            _isPlaySE = false;
            float duration = GetDuration(owner);
            _magic.fillAmount = Mathf.Clamp01(1f - cooldown / duration);
        }
        else
        {
            if (!_isPlaySE && _type == InGameManager.Instance.MyType())
            {
                _source.PlayOneShot(_clip);
                _isPlaySE = true;
            }

            _magic.fillAmount = 1f;
        }
    }

    private float GetDuration(Player player) => player.CustomProperties.TryGetValue(ExCooldownSync.DurationKey, out var d) ? (float)d : 5f;
}
