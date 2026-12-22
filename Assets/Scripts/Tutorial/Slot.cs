using UnityEngine;
using Image = UnityEngine.UI.Image;

public class Slot : MonoBehaviour
{
    private Image img;

    private void Awake()
    {
        img = GetComponent<Image>();
        img.color = Color.clear;
    }

    public void AddItem(Sprite icon)
    {
        img.sprite = icon;
        img.color = Color.white;
    }

    public void Clear()
    {
        img.color = Color.clear;
    }
}
