using DG.Tweening;
using UnityEngine;

public class TitleAnimation : MonoBehaviour
{
    [SerializeField]
    private Vector3 MaxScale;
    [SerializeField]
    private Ease ease;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.DOScale(MaxScale, 0.5f).SetEase(ease);
    }
}
