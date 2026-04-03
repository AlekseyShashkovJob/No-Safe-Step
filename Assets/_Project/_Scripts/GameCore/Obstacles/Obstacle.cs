using UnityEngine;
using UnityEngine.UI;

namespace GameCore.Obstacles
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(Image))]
    public class Obstacle : MonoBehaviour
    {
        private RectTransform _rectTransform;
        private Image _image;

        private Vector2 _center;
        private float _orbitRadius;
        private float _orbitSpeed;
        private float _currentAngle;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _image = GetComponent<Image>();
        }

        public void Initialize(Vector2 center, float orbitRadius, float startAngle, float orbitSpeedDeg, Sprite sprite)
        {
            if (_rectTransform == null)
                _rectTransform = GetComponent<RectTransform>();
            if (_image == null)
                _image = GetComponent<Image>();

            _center = center;
            _orbitRadius = orbitRadius;
            _currentAngle = startAngle;
            _orbitSpeed = orbitSpeedDeg * Mathf.Deg2Rad;
            _image.sprite = sprite;

            transform.SetAsLastSibling();
            UpdatePosition();
        }

        private void Update()
        {
            _currentAngle -= _orbitSpeed * Time.deltaTime;
            UpdatePosition();
        }

        private void UpdatePosition()
        {
            float x = _center.x + Mathf.Cos(_currentAngle) * _orbitRadius;
            float y = _center.y + Mathf.Sin(_currentAngle) * _orbitRadius;
            _rectTransform.anchoredPosition = new Vector2(x, y);
        }
    }
}

