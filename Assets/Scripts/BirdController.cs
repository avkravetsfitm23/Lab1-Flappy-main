using UnityEngine;

namespace FlappyBird
{
    public class BirdController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _jumpForce = 6f;
        [SerializeField] private float _rotationSpeed = 8f;
        [SerializeField] private float _maxUpRotation = 35f;
        [SerializeField] private float _maxDownRotation = -70f;

        private Rigidbody2D _rigidbody;
        private bool _isDead;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (_isDead) return;

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                Jump();
            }

            RotateBird();
        }

        private void Jump()
        {
            if (_rigidbody == null) return;

            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
        }

        private void RotateBird()
        {
            if (_rigidbody == null) return;

            float targetRotation = _rigidbody.linearVelocity.y > 0
                ? _maxUpRotation
                : _maxDownRotation;

            Quaternion targetQuaternion = Quaternion.Euler(0f, 0f, targetRotation);

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetQuaternion,
                _rotationSpeed * Time.deltaTime
            );
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            Die();
        }

        private void Die()
        {
            if (_isDead) return;

            _isDead = true;

            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
        }
    }
}