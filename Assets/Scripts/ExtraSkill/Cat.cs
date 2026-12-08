public class Cat : IExtra
{
    private float waitTime = 1;

    public void OnEnter(ExtraSkill skill)
    {
        skill.Cliker.SetWaitTime(waitTime);
    }
}