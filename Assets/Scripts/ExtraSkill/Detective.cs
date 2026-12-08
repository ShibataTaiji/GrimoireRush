public class Detective : IExtra
{
    private string[] Target = {"自分", "敵","両者"};
    private int value;
    public void OnEnter(ExtraSkill skill)
    {
        int Index = UnityEngine.Random.Range(0,Target.Length);
        value = UnityEngine.Random.Range(-150, 151);

        UnityEngine.Debug.Log(Target[Index] + "のＨＰを" + value + "足す");
    }
}
