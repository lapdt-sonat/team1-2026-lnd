using UnityEngine;
using UnityEngine.EventSystems;

namespace GardenPreview
{
    public sealed class PreviewDragArea : MonoBehaviour, IDragHandler
    {
        [SerializeField] private ItemPreviewController controller;
        [SerializeField] private Canvas canvas;

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                controller.Rotate(eventData.delta / canvas.scaleFactor);
        }
    }
}
