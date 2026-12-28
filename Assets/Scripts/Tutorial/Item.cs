using UnityEngine;

namespace Tutorial
{
    public class Item : MonoBehaviour
    {
        [SerializeField]
        private float _speed;

        private void Update()
        {
            if (transform.position.y > -4)
            {
                transform.Translate(0, -_speed * Time.deltaTime, 0);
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

        public void ChangeSpeed(float speed)
        {
            _speed = speed;
        }
    }
}

