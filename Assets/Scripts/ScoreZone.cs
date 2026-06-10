using UnityEngine;

namespace FlappyBird
{
    public class ScoreZone : MonoBehaviour
    {
        [SerializeField] private int _scoreAmount = 1;

        private bool _wasScored;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_wasScored) return;

            if (other.GetComponent<BirdController>() != null)
            {
                _wasScored = true;

                if (GameManager.Instance != null)
                    GameManager.Instance.AddScore(_scoreAmount);
            }
        }
    }
}