using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace FlappyBird
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("UI")]
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private GameObject _gameOverPanel;

        private int _score;
        private bool _isGameOver;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            Time.timeScale = 1f;
            _score = 0;
            _isGameOver = false;

            UpdateScoreUI();

            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(false);
        }

        public void AddScore(int amount)
        {
            if (_isGameOver) return;

            _score += amount;
            UpdateScoreUI();
        }

        public void GameOver()
        {
            if (_isGameOver) return;

            _isGameOver = true;

            if (_gameOverPanel != null)
                _gameOverPanel.SetActive(true);

            Time.timeScale = 0f;
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void UpdateScoreUI()
        {
            if (_scoreText != null)
                _scoreText.text = _score.ToString();
        }
    }
}