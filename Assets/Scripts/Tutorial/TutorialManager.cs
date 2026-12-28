using System.Collections;
using TMPro;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _text;
    [SerializeField]
    private GameObject AttackItem;
    [SerializeField]
    Vector2 pos;
    private bool isDropItem = false;
    private float timer = 0f;

    public static int ClearCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FadeManager.Instance.FadeIn();
        StartCoroutine(PlayTutorial());
    }

    private void Update()
    {
        if (!isDropItem) return;

        if(timer > 0.2f)
        {
            GameObject obj = Instantiate(AttackItem, pos, Quaternion.identity);
            obj.GetComponent<Tutorial.Item>().ChangeSpeed(5f);
            timer = 0;
        }
        else
        {
            timer += Time.deltaTime;
        }
    }

    IEnumerator PlayTutorial()
    {
        ClearCount = 0;
        Instantiate(AttackItem, pos, Quaternion.identity);
        _text.text = "アイテムを左クリックでゲット！！";
        yield return new WaitUntil(() => ClearCount >= 1);
        ClearCount = 0;
        _text.text = "アイテムスロットをアイテムで埋めろ！";

        for (int i = 0; i < 2; i++)
        {
            Instantiate(AttackItem, pos, Quaternion.identity);
            yield return new WaitForSeconds(3f);
        }

        yield return new WaitUntil(() => ClearCount >= 2);
        ClearCount = 0;
        _text.text = "スロットが溜まると自動でアイテムが使われる";
        yield return new WaitForSeconds(1f);
        _text.text = "あとはひたすらアイテムを取りまくれ！！";
        isDropItem = true;
        yield return new WaitForSeconds(5f);
        isDropItem = false;
        FadeManager.Instance.FadeOutLoadScene("Title");
    }
}
