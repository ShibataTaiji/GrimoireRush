public class Cat : IExtra
{
    private float waitTime = 3;

    public void OnEnter(ExtraSkill skill)
    {
        skill.Cliker.SetWaitTime(waitTime);
    }
}