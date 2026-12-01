using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    public PlayerType Type;
    [SerializeField]
    private TextMeshProUGUI _text;

    private void Awake()
    {
        if (Type == InGameManager.Instance.MyType())
        {
            _text.text = "You";
        }
        else
        {
            _text.text = "Enemy";
        }
    }
}
