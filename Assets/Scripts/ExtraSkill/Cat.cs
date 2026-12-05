using System.Collections;
using UnityEngine;

public class Cat : IExtra
{
    public void OnEnter()
    {
        InGameManager.Instance.ChangeInvincible(true);
    }
}
