using Photon.Pun;
using TMPro;
using UnityEngine;

public class DamageTextAnimation : MonoBehaviourPun
{
    private TextMeshProUGUI _text;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        _text = GetComponent<TextMeshProUGUI>();
    }

    public void AddHP(int value)
    {
        photonView.RPC(nameof(AddHPAnim), RpcTarget.AllBuffered, value);
    }

    public void OnDamage(int value)
    {
        animator.SetTrigger("Damage");
        _text.text = (-value).ToString();
    }

    [PunRPC]
    public void AddHPAnim(int value)
    {
        animator.SetTrigger("AddHP");
        _text.text = "+" + value.ToString();
    }
}
