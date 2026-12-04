using UnityEngine;

public class MagicRotate : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(0, 0, 5 * Time.deltaTime);
    }
}
