using UnityEngine;

public class WinOrLose
{
    public static bool isWin = false;

    public static void OnJudge(GameObject win,GameObject lose)
    {
        if(isWin)
        {
            win.SetActive(true);
            lose.SetActive(false);
        }
        else
        {
            win.SetActive(false);
            lose.SetActive(true);
        }
    }
}
