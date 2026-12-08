using TMPro;
using UnityEngine;

public class WinOrLose
{
    public static bool isWin = false;

    public static void OnJudge(TextMeshProUGUI text)
    {
        if(isWin)
        {
            text.text = "Win!!";
        }
        else
        {
            text.text = "Lose";
        }
    }
}
