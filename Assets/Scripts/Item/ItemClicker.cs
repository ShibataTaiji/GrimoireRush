using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemClicker : MonoBehaviour
{
    public static event Action OnClick;
    [SerializeField] private Camera _camera;

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 worldPos = _camera.ScreenToWorldPoint(screenPos);

        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if (hit != null && hit.TryGetComponent(out Item item))
        {
            item.Pick();
            OnClick?.Invoke();
        }
    }
}
