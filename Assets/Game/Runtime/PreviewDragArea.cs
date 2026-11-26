using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace GardenPreview
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class PreviewDragArea : MonoBehaviour, IInitializePotentialDragHandler,
        IPointerDownHandler, IPointerUpHandler, IDragHandler, IScrollHandler
    {
        [SerializeField] private ItemPreviewController controller;

        private const int NoPointer = int.MinValue;
        private const float WheelZoomPerTick = 0.16f;
        private const float MinimumPinchDistance = 8f;
        private static readonly Vector2 DragReferenceSize = new(516f, 392f);

        private RectTransform surface;
        private int firstPointer = NoPointer;
        private int secondPointer = NoPointer;
        private Vector2 firstPosition;
        private Vector2 secondPosition;
        private bool firstIsTouch;
        private float pinchDistance;

        private void Awake() => surface = (RectTransform)transform;

        private void OnDisable()
        {
            firstPointer = secondPointer = NoPointer;
            pinchDistance = 0f;
        }

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                eventData.useDragThreshold = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !TryGetPosition(eventData, out Vector2 position))
                return;

            bool isTouch = eventData is ExtendedPointerEventData { pointerType: UIPointerType.Touch };
            if (firstPointer == NoPointer)
            {
                firstPointer = eventData.pointerId;
                firstPosition = position;
                firstIsTouch = isTouch;
            }
            else if (firstIsTouch && isTouch && eventData.pointerId != firstPointer && secondPointer == NoPointer)
            {
                secondPointer = eventData.pointerId;
                secondPosition = position;
                pinchDistance = Vector2.Distance(firstPosition, secondPosition);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !TryGetPosition(eventData, out Vector2 position))
                return;

            if (eventData.pointerId == firstPointer)
            {
                if (secondPointer == NoPointer)
                {
                    Vector2 size = surface.rect.size;
                    Vector2 delta = position - firstPosition;
                    if (size.x > 0f && size.y > 0f)
                        controller.Rotate(new Vector2(delta.x * DragReferenceSize.x / size.x, delta.y * DragReferenceSize.y / size.y));
                }

                firstPosition = position;
            }
            else if (eventData.pointerId == secondPointer)
            {
                secondPosition = position;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            if (eventData.pointerId == firstPointer)
            {
                firstPointer = secondPointer;
                firstPosition = secondPosition;
                secondPointer = NoPointer;
            }
            else if (eventData.pointerId == secondPointer)
            {
                secondPointer = NoPointer;
            }
        }

        public void OnScroll(PointerEventData eventData)
        {
            float tickSize = eventData.currentInputModule is InputSystemUIInputModule input
                ? Mathf.Max(Mathf.Abs(input.scrollDeltaPerTick), 0.01f)
                : 1f;
            float ticks = Mathf.Clamp(eventData.scrollDelta.y / tickSize, -8f, 8f);
            controller.ZoomBy(Mathf.Exp(ticks * WheelZoomPerTick));
        }

        private void LateUpdate()
        {
            if (secondPointer == NoPointer)
                return;

            // Combine both pointer positions before applying zoom so a two-finger pan does not jitter.
            float distance = Vector2.Distance(firstPosition, secondPosition);
            if (distance >= MinimumPinchDistance && pinchDistance >= MinimumPinchDistance)
                controller.ZoomBy(distance / pinchDistance);

            pinchDistance = distance;
        }

        private bool TryGetPosition(PointerEventData eventData, out Vector2 position) =>
            RectTransformUtility.ScreenPointToLocalPointInRectangle(surface, eventData.position, eventData.pressEventCamera, out position);
    }
}
