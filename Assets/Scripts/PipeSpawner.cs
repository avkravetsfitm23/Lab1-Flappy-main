using UnityEngine;

namespace FlappyBird
{
    public class PipeSpawner : MonoBehaviour
    {
        [Header("Pipe")]
        [SerializeField] private GameObject _pipePrefab;

        [Header("Spawn Settings")]
        [SerializeField] private float _spawnInterval = 2f;
        [SerializeField] private float _minY = -2f;
        [SerializeField] private float _maxY = 2f;

        private float _timer;

        private void Start()
        {
            _timer = 0f;
        }

        private void Update()
        {
            _timer -= Time.deltaTime;

            if (_timer <= 0f)
            {
                SpawnPipe();
                _timer = _spawnInterval;
            }
        }

        private void SpawnPipe()
        {
            if (_pipePrefab == null) return;

            float randomY = Random.Range(_minY, _maxY);
            Vector3 spawnPosition = new Vector3(transform.position.x, randomY, 0f);

            Instantiate(_pipePrefab, spawnPosition, Quaternion.identity);
        }
    }
}