using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameCore.Level;
using GameCore.Obstacles;

namespace GameCore.Player
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class Chicken : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 800f;
        [SerializeField] private float _jumpHeight = 150f;
        [SerializeField] private float _nestOffset = 10f;

        [Header("Animation")]
        [SerializeField] private ChickenAnimator _animator;

        private RectTransform _rectTransform;
        private IReadOnlyList<Vector2> _nestPositions;
        private Action<int> _onNestReached;
        private Action<int> _onNestScored;
        private int _currentNestIndex;
        private bool _isMoving;

        public bool IsMoving => _isMoving;
        public int CurrentNestIndex => _currentNestIndex;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        public void Initialize(
            IReadOnlyList<Vector2> nestPositions,
            Action<int> onNestReached,
            Action<int> onNestScored)
        {
            if (_rectTransform == null)
                _rectTransform = GetComponent<RectTransform>();

            _nestPositions = nestPositions;
            _onNestReached = onNestReached;
            _onNestScored = onNestScored;
            _currentNestIndex = 0;
            _isMoving = false;

            _rectTransform.anchoredPosition = GetNestPosition(0);
            transform.SetAsLastSibling();

            _animator.PlayIdle();
        }

        public void JumpToNext()
        {
            if (_isMoving) return;
            if (_nestPositions == null) return;
            if (!GameManager.Instance.IsGameActive) return;

            int nextIndex = _currentNestIndex + 1;

            if (nextIndex >= _nestPositions.Count) return;

            StartCoroutine(JumpRoutine(nextIndex));
        }

        private IEnumerator JumpRoutine(int targetIndex)
        {
            _isMoving = true;
            _animator.PlayMove();

            Vector2 startPos = _rectTransform.anchoredPosition;
            Vector2 endPos = GetNestPosition(targetIndex);

            float distance = Vector2.Distance(startPos, endPos);
            float duration = distance / _moveSpeed;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float smoothT = Mathf.SmoothStep(0f, 1f, t);

                Vector2 currentPos = Vector2.Lerp(startPos, endPos, smoothT);

                float arc = _jumpHeight * 4f * t * (1f - t);
                currentPos.y += arc;

                _rectTransform.anchoredPosition = currentPos;
                yield return null;
            }

            _rectTransform.anchoredPosition = endPos;
            _currentNestIndex = targetIndex;
            _isMoving = false;

            _animator.PlayIdle();

            _onNestReached?.Invoke(targetIndex);

            if (_currentNestIndex >= _nestPositions.Count - 1)
            {
                GameManager.Instance.WinGame();
                yield break;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!GameManager.Instance.IsGameActive) return;

            if (other.CompareTag("Obstacle"))
            {
                Misc.Services.VibroManager.Vibrate();
                GameManager.Instance.LoseGame();
                return;
            }

            if (_isMoving && other.CompareTag("Nest"))
            {
                Nest nest = other.GetComponent<Nest>();

                if (nest != null && !nest.IsScored)
                {
                    Misc.Services.VibroManager.Vibrate();
                    nest.MarkAsScored();
                    _onNestScored?.Invoke(nest.Index);
                }
            }
        }

        private Vector2 GetNestPosition(int index)
        {
            return _nestPositions[index] + Vector2.up * _nestOffset;
        }
    }
}