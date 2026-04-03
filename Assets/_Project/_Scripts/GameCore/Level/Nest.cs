using UnityEngine;

namespace GameCore.Level
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class Nest : MonoBehaviour
    {
        public int Index { get; private set; }
        public bool IsScored { get; private set; }

        public void Setup(int index)
        {
            Index = index;
            IsScored = false;
        }

        public void MarkAsScored()
        {
            IsScored = true;
        }
    }
}