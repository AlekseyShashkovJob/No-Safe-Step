using System.Collections.Generic;
using UnityEngine;
using GameCore.Player;
using GameCore.Pool;
using GameCore.Obstacles;

namespace GameCore.Level
{
    public class LevelGenerator : MonoBehaviour
    {
        [SerializeField] private ObjectPool _nestPool;
        [SerializeField] private ObjectPool _obstaclePool;
        [SerializeField] private GameZone _gameZone;
        [SerializeField] private Chicken _chicken;

        [Space, Header("Level Settings")]
        [SerializeField] private int _minNests = 10;
        [SerializeField] private int _maxNests = 20;
        [SerializeField] private int _visibleNests = 3;

        [Space, Header("Spacing")]
        [SerializeField] private float _minVerticalSpacing = 520f;
        [SerializeField] private float _maxVerticalSpacing = 700f;
        [SerializeField] private float _edgePadding = 50f;

        [Space, Header("Obstacles")]
        [SerializeField] private Sprite[] _obstacleSprites;
        [SerializeField] private float _orbitRadius = 330f;
        [SerializeField] private float _orbitSpeed = 90f;
        [SerializeField] private int _minObstacles = 1;
        [SerializeField] private int _maxObstacles = 3;

        private readonly List<Vector2> _nestPositions = new List<Vector2>();
        private readonly Dictionary<int, GameObject> _activeNests = new Dictionary<int, GameObject>();
        private readonly Dictionary<int, List<GameObject>> _activeObstacles = new Dictionary<int, List<GameObject>>();

        public IReadOnlyList<Vector2> NestPositions => _nestPositions;
        public int TotalNests => _nestPositions.Count;

        public void GenerateLevel()
        {
            ClearLevel();
            GeneratePositions();
            ActivateInitialNests();
            _chicken.Initialize(_nestPositions, OnChickenMoved, OnNestScored);
        }

        public void OnChickenMoved(int arrivedAtIndex)
        {
            DeactivateNest(arrivedAtIndex - 1);

            int aheadIndex = arrivedAtIndex + _visibleNests - 1;

            if (aheadIndex < _nestPositions.Count)
                ActivateNest(aheadIndex);

            _chicken.transform.SetAsLastSibling();
        }

        private void OnNestScored(int nestIndex)
        {
            int points = 0;

            if (_activeObstacles.TryGetValue(nestIndex, out List<GameObject> obstacles))
                points = obstacles.Count;

            DespawnObstacles(nestIndex);
            GameManager.Instance.AddScore(Mathf.Max(1, points));
        }

        private void GeneratePositions()
        {
            Rect bounds = _gameZone.Bounds;
            Vector2 nestSize = _nestPool.PrefabSize;
            float nestHalfWidth = nestSize.x * 0.5f;
            float nestHalfHeight = nestSize.y * 0.5f;

            float obstacleHeight = _obstaclePool.PrefabSize.y;
            float minSpacing = Mathf.Max(_minVerticalSpacing, obstacleHeight * 2f);

            float halfWidth = bounds.width * 0.5f - nestHalfWidth - _edgePadding;
            float startY = bounds.yMin + nestHalfHeight + _edgePadding;

            int count = Random.Range(_minNests, _maxNests + 1);
            float currentY = startY;

            for (int i = 0; i < count; i++)
            {
                float x = Random.Range(-halfWidth, halfWidth);
                _nestPositions.Add(new Vector2(x, currentY));
                currentY += Random.Range(minSpacing, _maxVerticalSpacing);
            }
        }

        private void ActivateInitialNests()
        {
            int count = Mathf.Min(_visibleNests, _nestPositions.Count);

            for (int i = 0; i < count; i++)
                ActivateNest(i);
        }

        private void ActivateNest(int index)
        {
            if (_activeNests.ContainsKey(index)) return;

            GameObject obj = _nestPool.Get();
            RectTransform rect = obj.GetComponent<RectTransform>();
            rect.anchoredPosition = _nestPositions[index];

            Nest nest = obj.GetComponent<Nest>();
            nest.Setup(index);

            if (index == 0)
                nest.MarkAsScored();

            _activeNests[index] = obj;

            if (index > 0)
                SpawnObstacles(index);
        }

        private void SpawnObstacles(int nestIndex)
        {
            int count = Random.Range(_minObstacles, _maxObstacles + 1);
            float angleStep = 360f / count;
            float startAngle = Random.Range(0f, 360f);

            List<GameObject> obstacles = new List<GameObject>();

            for (int i = 0; i < count; i++)
            {
                GameObject obj = _obstaclePool.Get();
                Obstacle obstacle = obj.GetComponent<Obstacle>();

                Sprite sprite = _obstacleSprites[Random.Range(0, _obstacleSprites.Length)];
                float angle = (startAngle + angleStep * i) * Mathf.Deg2Rad;

                obstacle.Initialize(
                    _nestPositions[nestIndex],
                    _orbitRadius,
                    angle,
                    _orbitSpeed,
                    sprite
                );

                obstacles.Add(obj);
            }

            _activeObstacles[nestIndex] = obstacles;
            _chicken.transform.SetAsLastSibling();
        }

        private void DespawnObstacles(int nestIndex)
        {
            if (_activeObstacles.TryGetValue(nestIndex, out List<GameObject> obstacles))
            {
                foreach (var obj in obstacles)
                    _obstaclePool.Return(obj);

                _activeObstacles.Remove(nestIndex);
            }
        }

        private void DeactivateNest(int index)
        {
            DespawnObstacles(index);

            if (_activeNests.TryGetValue(index, out GameObject obj))
            {
                _nestPool.Return(obj);
                _activeNests.Remove(index);
            }
        }

        private void ClearLevel()
        {
            _obstaclePool.ReturnAll();
            _nestPool.ReturnAll();
            _nestPositions.Clear();
            _activeNests.Clear();
            _activeObstacles.Clear();
        }
    }
}