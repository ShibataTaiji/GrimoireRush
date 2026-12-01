using Photon.Pun;
using UnityEngine;

public class Item : MonoBehaviour
{
    public PartType Type => _type;

    [SerializeField]
    private ItemDataBase _dataBase;
    [SerializeField]
    private PartType _type;
    [SerializeField] private float _speed = 12f;
    [SerializeField] private AudioClip _clip;

    void Update()
    {
        transform.Translate(Vector2.left * _speed * Time.deltaTime);
        if (transform.position.x < -15f) Destroy(gameObject);
    }

    public void Pick()
    {
        switch (_type)
        {
            case PartType.Attack:
                InGameManager.Instance.AddAttackValue(10);
                break;
            case PartType.Buff:
                InGameManager.Instance.AddBuff();
                break;
        }

        AudioManager.Instance.PlaySE(_clip);
        _dataBase.ChangePart(this);

        Destroy(gameObject);
    }
}

public enum PartType { Attack, Buff, Heal, Defense }
