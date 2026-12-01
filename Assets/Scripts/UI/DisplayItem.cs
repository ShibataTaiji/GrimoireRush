using UnityEngine;
using UnityEngine.InputSystem;
using Image = UnityEngine.UI.Image;

public class DisplayItem : MonoBehaviour
{
    [SerializeField]
    private PlayerType _type;
    [SerializeField]
    private Image[] _icons;
    [SerializeField]
    private ItemDataBase _dataBase;
    [SerializeField]
    private Color _reset;

    private void Awake()
    {
        ResetIcons();
        ItemClicker.OnClick += UpdateUI;
    }

    private void OnDestroy()
    {
        ItemClicker.OnClick -= UpdateUI;
    }

    private void ResetIcons()
    {
        foreach (var icon in _icons)
        {
            icon.sprite = null;
            icon.color = _reset;
        }
    }

    private void UpdateUI()
    {
        foreach(var icon in _icons)
        {
            if (icon.sprite == null)
            {
                Color c = icon.color;
                c.a = 1;
                icon.color = c;
                icon.sprite = _dataBase.SetIcon();
                return;
            }
        }
    }
}
