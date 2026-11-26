using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GardenPreview
{
    public sealed class ItemPreviewController : MonoBehaviour
    {
        [Header("Catalog")]
        [SerializeField] private ItemCatalog catalog;
        [SerializeField] private ItemTile tilePrefab;
        [SerializeField] private ScrollRect scroll;
        [Header("Preview")]
        [SerializeField] private Camera previewCamera;
        [SerializeField] private Transform rotationPivot;
        [SerializeField] private Transform scalePivot;
        [SerializeField] private Text title;
        [SerializeField] private Text description;
        [SerializeField] private Image itemAccent;
        [SerializeField] private Vector2 defaultAngles = new(5f, -22f);
        [Header("Navigation")]
        [SerializeField] private GameObject gallery;
        [SerializeField] private GameObject landing;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button openButton;
        [Header("Feedback")]
        [SerializeField] private CanvasGroup selectionFlash;
        [SerializeField] private AudioSource selectionAudio;

        private ItemTile[] tiles;
        private GameObject model;
        private float yaw;
        private float pitch;
        private float remainingFeedback;
        private const float FeedbackDuration = 0.24f;
        public int CurrentIndex { get; private set; } = -1;

        private void Start()
        {
            tiles = new ItemTile[catalog.Count];
            for (int index = 0; index < tiles.Length; index++)
            {
                ItemEntry item = catalog.GetItem(index);
                if (item == null || item.Prefab == null)
                    continue;

                ItemTile tile = Instantiate(tilePrefab, scroll.content);
                tile.name = item.Id;
                tile.Bind(item, index, Select);
                tile.SetSelected(false);
                tiles[index] = tile;
            }

            resetButton.onClick.AddListener(ResetRotation);
            backButton.onClick.AddListener(CloseGallery);
            openButton.onClick.AddListener(OpenGallery);
            OpenGallery();
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && gallery.activeSelf)
                CloseGallery();

            if (remainingFeedback <= 0f)
                return;

            remainingFeedback = Mathf.Max(0f, remainingFeedback - Time.unscaledDeltaTime);
            float progress = 1f - remainingFeedback / FeedbackDuration;
            float ease = 1f - (1f - progress) * (1f - progress);
            scalePivot.localScale = Vector3.one * Mathf.Lerp(0.87f, 1f, ease);
            selectionFlash.alpha = Mathf.Max(0f, Mathf.Sin(Mathf.PI * progress) * 0.6f);
        }

        public void Select(int index) => Show(index, true);

        public void Rotate(Vector2 delta)
        {
            yaw -= delta.x * 0.5f;
            pitch = Mathf.Clamp(pitch + delta.y * 0.42f, -55f, 55f);
            UpdateRotation();
        }

        public void ResetRotation()
        {
            pitch = defaultAngles.x;
            yaw = defaultAngles.y;
            UpdateRotation();
        }

        public void OpenGallery()
        {
            landing.SetActive(false);
            gallery.SetActive(true);
            previewCamera.enabled = true;
            Canvas.ForceUpdateCanvases();
            scroll.StopMovement();
            scroll.horizontalNormalizedPosition = 0f;

            if (Show(catalog.DefaultIndex, false))
            {
                RevealSelection();
                return;
            }

            for (int index = 0; index < catalog.Count; index++)
            {
                if (Show(index, false))
                {
                    RevealSelection();
                    return;
                }
            }

            title.text = "No items available";
            description.text = "Add a prefab to the item catalog.";
        }

        public void CloseGallery()
        {
            StopFeedback();
            scroll.StopMovement();
            previewCamera.enabled = false;
            gallery.SetActive(false);
            landing.SetActive(true);
        }

        private void RevealSelection()
        {
            Rect viewport = scroll.viewport.rect;
            float scrollableWidth = scroll.content.rect.width - viewport.width;
            if (scrollableWidth <= 0f)
                return;

            Bounds cell = RectTransformUtility.CalculateRelativeRectTransformBounds(
                scroll.viewport, tiles[CurrentIndex].transform);
            float overflow = Mathf.Max(0f, cell.max.x - viewport.xMax);
            scroll.horizontalNormalizedPosition = Mathf.Clamp01(overflow / scrollableWidth);
        }

        private bool Show(int index, bool playFeedback)
        {
            ItemEntry item = catalog.GetItem(index);
            if (item == null || item.Prefab == null)
                return false;

            if (index == CurrentIndex)
            {
                if (!playFeedback)
                    ResetRotation();
                return true;
            }

            StopFeedback();
            if (model != null)
            {
                model.SetActive(false);
                model.transform.SetParent(null, false);
                Destroy(model);
            }

            if (CurrentIndex >= 0)
                tiles[CurrentIndex].SetSelected(false);

            rotationPivot.localRotation = Quaternion.identity;
            model = Instantiate(item.Prefab, scalePivot);
            int layer = rotationPivot.gameObject.layer;
            foreach (Transform part in model.GetComponentsInChildren<Transform>(true))
                part.gameObject.layer = layer;
            FrameModel();
            ResetRotation();

            CurrentIndex = index;
            tiles[index].SetSelected(true);
            title.text = item.Title;
            description.text = item.Description;
            itemAccent.color = item.Accent;

            if (playFeedback)
            {
                remainingFeedback = FeedbackDuration;
                scalePivot.localScale = Vector3.one * 0.87f;
                selectionAudio.Play();
            }
            return true;
        }

        private void FrameModel()
        {
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                return;

            Bounds bounds = renderers[0].bounds;
            foreach (Renderer part in renderers)
                bounds.Encapsulate(part.bounds);

            float size = bounds.extents.magnitude;
            if (size <= Mathf.Epsilon)
                return;

            float factor = 1.23f / size;
            model.transform.localScale *= factor;
            model.transform.position = scalePivot.position + (model.transform.position - bounds.center) * factor;
        }

        private void StopFeedback()
        {
            remainingFeedback = 0f;
            scalePivot.localScale = Vector3.one;
            selectionFlash.alpha = 0f;
            selectionAudio.Stop();
        }

        private void UpdateRotation() => rotationPivot.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
