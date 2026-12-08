public class Sister : IExtra
{
    public void OnEnter(ExtraSkill skill)
    {
        InGameManager.Instance.skillAddHP();
    }
}
