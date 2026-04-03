using GameCore.Constants;
using GameCore.Level;
using Misc.Data;
using Misc.SceneManagment;
using TMPro;
using UnityEngine;
using View.UI.Game;

namespace GameCore
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public int CurrentScore { get; private set; }
        public int BestScore { get; private set; }
        public int TotalCoins { get; private set; }
        public bool IsGameActive { get; private set; }

        [Space, Header("UI")]
        [SerializeField] private VictoryScreen _winScreen;
        [SerializeField] private LoseScreen _loseScreen;
        [SerializeField] private TMP_Text _scoreText;

        [Space, Header("References")]
        [SerializeField] private SceneLoader _sceneLoader;
        [SerializeField] private LevelGenerator _levelGenerator;
        [SerializeField] private GameObject _player;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                LoadData();
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            _levelGenerator.GenerateLevel();
            StartGame();
        }

        public void StartGame()
        {
            CurrentScore = 0;
            IsGameActive = true;
            _player.SetActive(true);
            UpdateScoreUI();
        }

        public void AddScore(int amount = 1)
        {
            if (!IsGameActive) return;

            CurrentScore += amount;
            UpdateScoreUI();
        }

        public void WinGame()
        {
            if (!IsGameActive) return;

            IsGameActive = false;
            _player.SetActive(false);
            SaveSession();
            _winScreen.Show(CurrentScore, BestScore, RestartGame);
        }

        public void LoseGame()
        {
            if (!IsGameActive) return;

            IsGameActive = false;
            _player.SetActive(false);
            SaveSession();
            _loseScreen.Show(CurrentScore, BestScore, RestartGame);
        }

        private void RestartGame()
        {
            _sceneLoader.ChangeScene(SceneConstants.GAME_SCENE);
        }

        private void SaveSession()
        {
            TotalCoins += CurrentScore;

            if (CurrentScore > BestScore)
                BestScore = CurrentScore;

            SaveData();
        }

        private void UpdateScoreUI()
        {
            if (_scoreText != null)
                _scoreText.text = $"{CurrentScore}";
        }

        private void SaveData()
        {
            PlayerPrefs.SetInt(GameConstants.BEST_SCORE_KEY, BestScore);
            PlayerPrefs.SetInt(GameConstants.TOTAL_COINS_KEY, TotalCoins);
            PlayerPrefs.Save();
        }

        private void LoadData()
        {
            BestScore = PlayerPrefs.GetInt(GameConstants.BEST_SCORE_KEY, 0);
            TotalCoins = PlayerPrefs.GetInt(GameConstants.TOTAL_COINS_KEY, 0);
        }
    }
}