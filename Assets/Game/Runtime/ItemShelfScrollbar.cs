using UnityEngine;
using UnityEngine.UI;

namespace GardenPreview
{
    [RequireComponent(typeof(ScrollRect))]
    public sealed class ItemShelfScrollbar : MonoBehaviour
    {
        private ScrollRect scroll;

        private void OnEnable()
        {
            scroll = GetComponent<ScrollRect>();
            scroll.onValueChanged.AddListener(UpdateThumbSize);
        }

        private void OnDisable() => scroll.onValueChanged.RemoveListener(UpdateThumbSize);

        private void UpdateThumbSize(Vector2 position)
        {
            // ScrollRect includes the clamped inertia offset when sizing its handle.
            float contentWidth = scroll.content.rect.width;
            scroll.horizontalScrollbar.size = contentWidth > 0f
                ? Mathf.Clamp01(scroll.viewport.rect.width / contentWidth)
                : 1f;
        }
    }
}
