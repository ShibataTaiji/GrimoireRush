using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class DisplayItem : MonoBehaviour
{
    public Image[] Icons => _icons;

    [SerializeField]
    private Image[] _icons;
    [SerializeField]
    private ItemDataBase _dataBase;
    [SerializeField]
    private Color _reset;

    private void Awake()
    {
        ResetIcons();
    }

    public void ResetIcons()
    {
        foreach (var icon in _icons)
        {
            icon.sprite = null;
            icon.color = _reset;
        }
    }

    public void AddItem(InGameManager manager)
    {
        int counter = 0;

        foreach (var icon in _icons)
        {
            if (icon.sprite == null)
            {
                Color c = icon.color;
                c.a = 1;
                icon.color = c;
                icon.sprite = _dataBase.GetIcon();

                if (counter >= 2)
                {
                    StartCoroutine(WaitReset());   
                }
                return;
            }
            else
            {
                counter++;
            }
        }
    }

    IEnumerator WaitReset()
    {
        InGameManager.Instance.IsClick = false;
        yield return new WaitForSeconds(0.5f);
        InGameManager.Instance.IsClick = true;
        ResetIcons();
        Debug.Log("技の処理");
    }
}
