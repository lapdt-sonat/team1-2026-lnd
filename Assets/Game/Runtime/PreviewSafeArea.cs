using System;
using UnityEngine;

namespace GardenPreview
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class PreviewSafeArea : MonoBehaviour
    {
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform[] edgeArtwork = Array.Empty<RectTransform>();
        [SerializeField] private RectTransform previewPanel;
        [SerializeField] private RectTransform shelf;
        [SerializeField] private RectTransform shelfScroll;
        [SerializeField] private RectTransform shelfViewport;
        [SerializeField] private RectTransform shelfTrack;
        [SerializeField] private RectTransform homeContent;
        private RectTransform area;
        private Vector2 previousAreaSize;
        private static readonly Vector2 PhoneSize = new(350f, 756f);
        private static readonly Vector2 TabletPortraitSize = new(600f, 800f);
        private const float ShelfInset = 19f;

        private void Awake() => area = (RectTransform)transform;

        private void Start() => ApplySafeArea();

        private void LateUpdate() => ApplySafeArea();

        private void ApplySafeArea()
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
            Vector2 available = area.rect.size;
            if (available.x <= 0f || available.y <= 0f || available == previousAreaSize)
                return;

            previousAreaSize = available;
            float aspect = available.x / available.y;
            bool tabletPortrait = aspect >= 0.65f && aspect <= 1f;
            if (previewPanel != null)
                PlacePanels(tabletPortrait);

            Vector2 design = content.rect.size;
            float scale = Mathf.Min(1f, Mathf.Min(available.x / design.x, available.y / design.y));
            content.localScale = Vector3.one * scale;
            float artworkWidth = Mathf.Min(available.x / scale, design.x * 1.22f);
            foreach (RectTransform artwork in edgeArtwork)
                if (artwork != null)
                    artwork.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, artworkWidth);
        }

        private void PlacePanels(bool tabletPortrait)
        {
            Vector2 size = tabletPortrait ? TabletPortraitSize : PhoneSize;
            content.sizeDelta = size;
            previewPanel.localScale = Vector3.one * (tabletPortrait ? 1.14f : 1f);
            shelf.anchoredPosition = new Vector2(0f, shelf.rect.height - size.y);
            shelf.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
            float scrollWidth = size.x - 2f * ShelfInset;
            shelfScroll.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, scrollWidth);
            shelfViewport.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, scrollWidth);
            shelfTrack.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, scrollWidth - 11f);
            homeContent.localScale = Vector3.one * (tabletPortrait ? 1.12f : 1f);
        }
    }
}
