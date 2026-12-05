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

    public void OnDamage(int value)
    {
        Debug.Log("damage");
        photonView.RPC(nameof(SetText),RpcTarget.AllBuffered,value);
        animator.SetTrigger("Damage");
    }

    [PunRPC]
    void SetText(int value)
    {
        value *= -1;
        _text.text = value.ToString();
    }
}
