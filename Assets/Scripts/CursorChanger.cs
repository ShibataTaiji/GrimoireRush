using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorChanger : MonoBehaviour
{
    private static CursorChanger _instance;
    public static CursorChanger Insntance;
    [SerializeField]
    private RectTransform _cursor;
    [SerializeField]
    private Canvas _canvas;
    [SerializeField]
    private Vector2 _offset = Vector2.zero;

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (Mouse.current == null) return;
        Cursor.visible = false;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)_canvas.transform,
            mousePos,
            _canvas.worldCamera,
            out pos);
        _cursor.localPosition = pos + _offset;
    }
}
