public class Cat : IExtra
{
    private float waitTime = 2;

    public void OnEnter(ExtraSkill skill)
    {
        skill.Cliker.SetWaitTime(waitTime);
    }
}