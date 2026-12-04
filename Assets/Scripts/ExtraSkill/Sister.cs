public class Sister : IExtra
{
    public void OnEnter()
    {
        InGameManager.Instance.MaxHP();
    }
}
