public class Detective : IExtra
{
    public void OnEnter(ExtraSkill skill)
    {
        int enemyID = InGameManager.Instance.EnemyID();
        var enemyUI = InGameManager.Instance.GetPlayerUI(enemyID);
        enemyUI.Display.RemoveItem(enemyID);
    }
}