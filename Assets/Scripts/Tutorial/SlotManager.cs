using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SlotManager : MonoBehaviour
{
    [SerializeField]
    private Slot[] slots;
    [SerializeField]
    private Animator _enemy;
    [SerializeField]
    private Animator _effect;

    public void RemoveItem()
    {
        int counter = 0;
        foreach(var slot in slots)
        {
            var img = slot.GetComponent<Image>();

            if (img.color != Color.clear)
            {
                counter++;
            }
        }

        if(counter >= 3)
        {
            StartCoroutine(Remove());
        }
    }

    public void DisplayItem(Sprite icon)
    {
        foreach(var slot in slots)
        {
            var img = slot.GetComponent<Image>();
            if (img.color == Color.clear)
            {
                slot.AddItem(icon);
                return;
            }
        }
    }

    private IEnumerator Remove()
    {
        yield return new WaitForSeconds(0.1f);

        _enemy.SetTrigger("Damage");
        _effect.SetTrigger("Attack");

        foreach (var slot in slots)
        {
            slot.Clear();
        }
    }
}
