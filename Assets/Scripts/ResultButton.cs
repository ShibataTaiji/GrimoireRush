using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultButton : MonoBehaviour
{

    private void Start()
    {
        FadeManager.Instance.FadeIn();
    }

    public void OnClick()
    {
        FadeManager.Instance.FadeOutLoadScene("Title");
    }
}
