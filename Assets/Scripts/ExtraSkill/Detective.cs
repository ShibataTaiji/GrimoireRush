public class Detective : IExtra
{
    public void OnEnter()
    {
        InGameManager.Instance.ResetDifence();
    }
}
