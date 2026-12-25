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
    [SerializeField]
    private Animator _enemy;
    [SerializeField]
    private Animator _effect;

    public static int ClearCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FadeManager.Instance.FadeIn();
        StartCoroutine(PlayTutorial());
    }
    
    IEnumerator PlayTutorial()
    {
        ClearCount = 0;
        Instantiate(AttackItem, pos, Quaternion.identity);
        _text.text = "アイテムを左クリックでゲット！！";
        yield return new WaitUntil(() => ClearCount >= 1);
        ClearCount = 0;
        _text.text = "アイテムスロットをアイテムで埋めろ！";

        for(int i = 0; i < 2; i++)
        {
            Instantiate(AttackItem, pos, Quaternion.identity);
            yield return new WaitForSeconds(3f);
        }

        yield return new WaitUntil(() => ClearCount >= 2);
        ClearCount = 0;
        _text.text = "スロットが溜まると自動でアイテムが使われる";
        _enemy.SetTrigger("Damage");
        _effect.SetTrigger("Attack");
        yield return new WaitForSeconds(1f);
    }
}
