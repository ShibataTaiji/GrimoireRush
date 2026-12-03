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

    [SerializeField]
    private CanvasGroup _fade;

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(_fade);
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

    public void FadeOut()
    {
        _fade.blocksRaycasts = true;
        _fade.DOFade(1, 0.5f).SetEase(Ease.InOutSine).OnComplete(Complete);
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
        if (_fade.blocksRaycasts)
        {
            _fade.blocksRaycasts = false;
        }
        else
        {
            _fade.blocksRaycasts = true;
        }
    }
}
