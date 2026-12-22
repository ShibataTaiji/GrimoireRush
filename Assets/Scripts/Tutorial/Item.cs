using UnityEngine;

namespace Tutorial
{
    public class Item : MonoBehaviour
    {
        [SerializeField]
        private float speed;

        private void Update()
        {
            if (transform.position.y > -4)
            {
                transform.Translate(0, -speed * Time.deltaTime, 0);
            }
            else
            {
                Pick();
            }
        }

        public void Pick()
        {
            Destroy(gameObject);
        }
    }
}

