using Photon.Pun;
using UnityEngine;
using Random = UnityEngine.Random;

public class ItemSpawner : MonoBehaviour
{
    public bool IsSpawn => isSpanw;

    [SerializeField]
    GameObject[] _itemPrefabs;
    [SerializeField]
    private float _waitTime;
    private float time = 0;
    private bool isSpanw = false;

    public void ChangeSpawn(bool spawn)
    {
        isSpanw = spawn;
    }

    private Vector3 ItemPos()
    {
        float x = 9.9f;
        float y = Random.Range(-4.3f, 4.3f);
        return new Vector3(x, y, 0);
    }

    private void Update()
    {
        if (time > _waitTime && isSpanw)
        {
            SpawnItem();
        }
        else time += Time.deltaTime;
    }

    public void SpawnItem()
    {
        int itemIndex = Random.Range(0, _itemPrefabs.Length);

        PhotonNetwork.Instantiate(_itemPrefabs[itemIndex].name, ItemPos(), Quaternion.identity);
        time = 0;
    }
}
