using UnityEngine;

public class CursorChanger : MonoBehaviour
{
    [SerializeField]
    private Texture2D _cursorTexture;
    [SerializeField]
    private Vector2 _hotSpot = Vector2.zero;
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
        Cursor.SetCursor(_cursorTexture, _hotSpot, CursorMode.Auto);
    }
}
