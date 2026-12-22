using UnityEngine;
using UnityEngine.InputSystem;

public class Clicker : MonoBehaviour
{
    [SerializeField]
    private Camera cam;
    [SerializeField]
    private SlotManager manager;

    // Update is called once per frame
    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if (hit != null && hit.TryGetComponent(out Tutorial.Item item))
        {
            var icon = item.GetComponent<SpriteRenderer>();
            item.Pick();
            manager.DisplayItem(icon.sprite);
            manager.RemoveItem();
            TutorialManager.ClearCount++;
        }
    }
}
