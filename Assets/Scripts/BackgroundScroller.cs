using UnityEngine;

namespace FlappyBird
{
    public class BackgroundScroller : MonoBehaviour
    {
        [SerializeField] private float _speed = 1f;
        [SerializeField] private float _resetX = -18f;
        [SerializeField] private float _startX = 18f;

        private void Update()
        {
            transform.Translate(Vector2.left * _speed * Time.deltaTime);

            if (transform.position.x <= _resetX)
            {
                Vector3 position = transform.position;
                position.x = _startX;
                transform.position = position;
            }
        }
    }
}