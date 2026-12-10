using TMPro;
using UnityEngine;

public class JudgeTheOutcome : MonoBehaviour
{
    [SerializeField]
    private GameObject _winBackGround;
    [SerializeField]
    private GameObject _loseBackGround;

    private void Awake()
    {
        WinOrLose.OnJudge(_winBackGround,_loseBackGround);
    }
}
