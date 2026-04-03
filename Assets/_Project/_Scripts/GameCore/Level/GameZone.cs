using UnityEngine;
using UnityEngine.EventSystems;
using GameCore.Player;

namespace GameCore.Level
{
    [RequireComponent(typeof(UnityEngine.UI.Image))]
    public class GameZone : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Chicken _chicken;
        [SerializeField] private AudioClip _clickSound;

        private RectTransform _rectTransform;

        public RectTransform RectTransform => _rectTransform;
        public Rect Bounds => _rectTransform.rect;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameActive)
            {
                Misc.Services.SoundManager.Instance.PlayClick(_clickSound);
                _chicken.JumpToNext();
            }
        }
    }
}