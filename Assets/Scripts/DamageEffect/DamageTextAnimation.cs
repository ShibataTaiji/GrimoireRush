using DG.Tweening;
using Photon.Pun;
using TMPro;

public class DamageTextAnimation : MonoBehaviourPun
{
    private TextMeshProUGUI _text;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    public void SetText(int value)
    {
        value *= -1;
        _text.text = value.ToString();

        _text.DOFade(0, 1f).SetEase(Ease.InOutSine);
    }
}
