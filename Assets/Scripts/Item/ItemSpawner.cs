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
    [SerializeField]
    private float minX = 9.9f;
    [SerializeField]
    private float maxX = 9.9f;
    [SerializeField]
    private float minY = -4.3f;
    [SerializeField]
    private float maxY = 4.3f;
    private float time = 0;
    private bool isSpanw = false;

    public void ChangeSpawn(bool spawn)
    {
        isSpanw = spawn;
    }

    private Vector3 ItemPos()
    {
        float x = Random.Range(minX, maxX);
        float y = Random.Range(minY, maxY);
        return new Vector3(x, y, 0);
    }

    private void Update()
    {
        if (InGameManager.Instance.MyType() != PlayerType.Player1) return;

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
