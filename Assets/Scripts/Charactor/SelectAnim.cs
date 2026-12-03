using DG.Tweening;
using UnityEngine;

public class SelectAnim : MonoBehaviour
{
    private void OnEnable()
    {
        transform.DOMoveY(transform.position.y + 10, 2f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.OutSine);
    }
}
