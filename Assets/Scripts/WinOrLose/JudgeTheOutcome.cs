using TMPro;
using UnityEngine;

public class JudgeTheOutcome : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _text;

    private void Awake()
    {
        WinOrLose.OnJudge(_text);
    }
}
