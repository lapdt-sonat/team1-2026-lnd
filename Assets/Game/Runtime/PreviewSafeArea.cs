using System;
using UnityEngine;

namespace GardenPreview
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class PreviewSafeArea : MonoBehaviour
    {
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform[] edgeArtwork = Array.Empty<RectTransform>();
        private RectTransform area;

        private void Awake() => area = (RectTransform)transform;

        private void LateUpdate()
        {
            Rect safe = Screen.safeArea;
            if (Screen.width == 0 || Screen.height == 0)
                return;

            area.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            area.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            FitContent();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (area != null && content != null)
                FitContent();
        }

        private void FitContent()
        {
            Rect available = area.rect;
            Rect design = content.rect;
            float scale = Mathf.Min(1f, Mathf.Min(available.width / design.width, available.height / design.height));
            if (scale <= 0f)
                return;

            content.localScale = Vector3.one * scale;
            float artworkWidth = Mathf.Min(available.width / scale, design.width * 1.22f);
            foreach (RectTransform artwork in edgeArtwork)
            {
                if (artwork != null && !Mathf.Approximately(artwork.rect.width, artworkWidth))
                    artwork.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, artworkWidth);
            }
        }
    }
}
