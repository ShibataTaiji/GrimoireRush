using DG.Tweening;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField]
    private Vector3 _animationVec;
    [SerializeField,Header("アニメーションの半分の時間")]
    private float _animationTime;

    void Start()
    {
        transform.DOMoveY(_animationVec.y, _animationTime).
            SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }
}
