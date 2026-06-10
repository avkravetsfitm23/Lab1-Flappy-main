using UnityEngine;

namespace FlappyBird
{
    public class PipeMover : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _speed = 3f;

        [Header("Destroy")]
        [SerializeField] private float _destroyX = -12f;

        private void Update()
        {
            transform.Translate(Vector2.left * _speed * Time.deltaTime);

            if (transform.position.x <= _destroyX)
            {
                Destroy(gameObject);
            }
        }
    }
}