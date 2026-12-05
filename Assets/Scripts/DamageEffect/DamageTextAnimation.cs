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
        animator.SetTrigger("Damage");
        _text.text = (-value).ToString();
    }
}
