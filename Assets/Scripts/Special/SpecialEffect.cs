using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

public class SpecialEffect : MonoBehaviour
{
    [SerializeField] RectTransform target;
    [SerializeField] Image _icon;
    [SerializeField] float duration = 0.4f;

    public void Play()
    {
        StartCoroutine(Expand());
    }

    public IEnumerator Expand()
    {
        InGameManager.Instance.ItemSpawner.ChangeSpawn(false);
        InGameManager.Instance.IsClick = false;
        target.pivot = new Vector2(0f, 0.5f); // コードで指定してもOK
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float x = Mathf.Clamp01(t / duration);
            target.localScale = new Vector3(x, 1f, 1f);
            yield return null;
        }

        InGameManager.Instance.ItemSpawner.ChangeSpawn(false);
        InGameManager.Instance.IsClick = false;
        target.localScale = Vector3.one;
    }
}
