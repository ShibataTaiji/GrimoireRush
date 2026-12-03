using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeManager : MonoBehaviour
{
    private static FadeManager _instance;
    public static FadeManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<FadeManager>();

                if (_instance == null)
                {
                    GameObject obj = new GameObject("FadeManager");
                    _instance = obj.AddComponent<FadeManager>();
                }
            }
            return _instance;
        }
    }

    private CanvasGroup _fade;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            _fade = GetComponent<CanvasGroup>();
            DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    public void FadeIn()
    {
        _fade.blocksRaycasts = true;
        _fade.DOFade(0, 0.5f).SetEase(Ease.InOutSine).OnComplete(Complete);
    }

    public Tween FadeOut()
    {
        _fade.blocksRaycasts = true;
        return _fade.DOFade(1, 0.5f).SetEase(Ease.InOutSine);
    }

    public void FadeOutLoadScene(string name)
    {
        _fade.blocksRaycasts = true;
        _fade.DOFade(1, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            SceneManager.LoadScene(name);
        });
    }

    void Complete()
    {
        _fade.blocksRaycasts = false;
    }
}
