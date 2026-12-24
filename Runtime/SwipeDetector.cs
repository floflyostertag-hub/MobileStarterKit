using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace MobileStarterKit
{
    /// <summary>Put on a full-screen UI Image (raycast target) to detect swipes.</summary>
    public class SwipeDetector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Tooltip("Minimum distance as a fraction of the screen width.")]
        [SerializeField] float minDistance = 0.08f;

        public UnityEvent<Vector2> onSwipe = new UnityEvent<Vector2>();

        Vector2 start;

        public void OnPointerDown(PointerEventData e) => start = e.position;

        public void OnPointerUp(PointerEventData e)
        {
            Vector2 delta = e.position - start;
            if (delta.magnitude < Screen.width * minDistance) return;

            Vector2 direction = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
                ? new Vector2(Mathf.Sign(delta.x), 0)
                : new Vector2(0, Mathf.Sign(delta.y));
            onSwipe.Invoke(direction);
        }
    }
}
