using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemClicker : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    private float waitTime = 0;

    void Update()
    {
        if (waitTime > 0)
        {
            waitTime -= Time.deltaTime;
            return;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame || !InGameManager.Instance.IsClick || waitTime > 0) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 worldPos = _camera.ScreenToWorldPoint(screenPos);

        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if (hit != null && hit.TryGetComponent(out Item item))
        {
            item.Pick();
        }
        else
        {
            //waitTime = 1;
        }
    }
}
