using UnityEngine;

public class Cat : IExtra
{
    public void OnEnter()
    {
        Debug.Log("Cat");
        InGameManager.Instance.ChangeInvincible(true);
    }
}
