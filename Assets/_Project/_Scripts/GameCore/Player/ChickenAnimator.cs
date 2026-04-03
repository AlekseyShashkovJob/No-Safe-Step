using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Player
{
    [RequireComponent(typeof(Image))]
    public class ChickenAnimator : MonoBehaviour
    {
        [Header("Idle Sprites")]
        [SerializeField] private Sprite _idle1;
        [SerializeField] private Sprite _idle2;

        [Header("Move Sprites")]
        [SerializeField] private Sprite _move1;
        [SerializeField] private Sprite _move2;

        [Header("Settings")]
        [SerializeField] private float _frameInterval = 0.15f;

        private Image _image;
        private Sprite _frameA;
        private Sprite _frameB;
        private int _currentFrame;
        private float _timer;

        private void Awake()
        {
            _image = GetComponent<Image>();
        }

        public void PlayIdle()
        {
            if (_image == null)
                _image = GetComponent<Image>();

            _frameA = _idle1;
            _frameB = _idle2;
            ResetAnimation();
        }

        public void PlayMove()
        {
            if (_image == null)
                _image = GetComponent<Image>();

            _frameA = _move1;
            _frameB = _move2;
            ResetAnimation();
        }

        private void Update()
        {
            if (_frameA == null || _frameB == null) return;

            _timer += Time.deltaTime;

            if (_timer >= _frameInterval)
            {
                _timer -= _frameInterval;
                _currentFrame = 1 - _currentFrame;
                _image.sprite = _currentFrame == 0 ? _frameA : _frameB;
            }
        }

        private void ResetAnimation()
        {
            _currentFrame = 0;
            _timer = 0f;
            _image.sprite = _frameA;
        }
    }
}