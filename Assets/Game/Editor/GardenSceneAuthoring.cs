using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GardenPreview.Editor
{
    internal static class GardenSceneAuthoring
    {
        private const string AssetRoot = GardenArtAuthoring.AssetRoot;
        private const string FontPath = AssetRoot + "/Art/Fonts/BalooChettan2-Bold.ttf";
        private const string ScenePath = "Assets/Game/Scenes/Main.unity";
        private const string ThemePath = AssetRoot + "/Art/UI/BubbleBird/";
        private static Sprite round;
        private static Sprite outline;
        private static Font font;
        private static readonly Vector2 DesignSize = new(600, 1040);
        private static readonly Color Sky = ColorOf("59BADB");
        private static readonly Color Cream = ColorOf("FFF8DB");
        private static readonly Color Ink = ColorOf("49291C");
        private static readonly Color Muted = ColorOf("654331");
        private static readonly Color Green = ColorOf("395331");

        public static string Build()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != ScenePath || EditorApplication.isPlayingOrWillChangePlaymode)
                throw new System.InvalidOperationException("Open Main in edit mode.");

            ItemCatalog catalog = GardenArtAuthoring.CreateCatalog();
            GardenArtAuthoring.Folder(AssetRoot, "Art/UI");
            GardenArtAuthoring.Folder(AssetRoot, "Prefabs/UI");
            round = RoundedSprite("RoundedFill", false);
            outline = RoundedSprite("RoundedOutline", true);
            font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            if (font == null)
                throw new System.InvalidOperationException("The Hole3D font is missing.");
            ItemTile tile = CreateTilePrefab();

            GameObject previous = GameObject.Find("Garden Item Preview");
            if (previous != null)
                Object.DestroyImmediate(previous);

            var root = new GameObject("Garden Item Preview", typeof(ItemPreviewController), typeof(AudioSource));
            var controller = root.GetComponent<ItemPreviewController>();
            Camera mainCamera = Camera.main;
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = Sky;
            mainCamera.cullingMask = 0;
            mainCamera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            if (Object.FindFirstObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)).transform.SetParent(root.transform);

            RenderTexture target = PreviewTexture();
            Camera previewCamera = CreateStudio(root.transform, target, out Transform orbit, out Transform scalePivot);

            var canvasObject = new GameObject("Gallery Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(root.transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referenceResolution = DesignSize;
            Sprite forest = Theme("Background/bg_forest_sky.png");
            RectTransform backdrop = Stretch("Forest Background", canvas.transform);
            DrawSprite(backdrop, forest).preserveAspect = false;
            AspectRatioFitter backgroundFit = backdrop.gameObject.AddComponent<AspectRatioFitter>();
            backdrop.pivot = new Vector2(0.5f, 0.5f);
            backgroundFit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            backgroundFit.aspectRatio = forest.rect.width / forest.rect.height;

            RectTransform safe = Stretch("Safe Area", canvas.transform);
            RectTransform content = new GameObject("Portrait Layout", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(safe, false);
            content.sizeDelta = DesignSize;
            Wire(safe.gameObject.AddComponent<PreviewSafeArea>(), "content", content);

            RectTransform gallery = Stretch("Item Gallery", content);
            RibbonTitle(gallery, 37, 24, 471, 126, 49);
            Button back = Action(Box("Back Button", gallery, 505, 56, 60, 65),
                Theme("Buttons/btn_close.png"));

            Panel(Box("Preview Frame", gallery, 32, 155, 536, 412));
            RectTransform studio = Box("Preview Stage", gallery, 42, 165, 516, 392);
            Rounded(studio, Color.white);
            studio.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            RectTransform rawFrame = Stretch("Live 3D Render", studio);
            RawImage raw = rawFrame.gameObject.AddComponent<RawImage>();
            raw.texture = target;
            raw.raycastTarget = true;
            Wire(rawFrame.gameObject.AddComponent<PreviewDragArea>(), "controller", controller);
            RectTransform flashFrame = Stretch("Selection Flash", studio);
            Image flashOutline = Rounded(flashFrame, ColorOf("FCF3A6"), outline);
            flashOutline.raycastTarget = false;
            CanvasGroup flash = flashFrame.gameObject.AddComponent<CanvasGroup>();
            flash.alpha = 0;
            flash.blocksRaycasts = false;
            flash.interactable = false;
            Button reset = Action(Box("Reset Rotation", studio, 384, 12, 119, 43),
                Theme("Buttons/btn_color_blue.png"), "Reset view", 17);
            Rounded(Box("Drag Hint Chip", studio, 86, 344, 344, 34), ColorOf("FAF4DA"));
            Label("Drag Hint", studio, 86, 344, 344, 34, "Drag to rotate / Scroll or pinch to zoom", 16, Green, TextAnchor.MiddleCenter);

            RectTransform details = Box("Item Details", gallery, 32, 580, 536, 144);
            Panel(details);
            Image accent = Rounded(Box("Item Accent", details, 17, 22, 8, 98), ColorOf("F9DEDA"));
            Text itemTitle = Label("Selected Item Title", details, 39, 12, 462, 52, "Strawberry", 38, Ink);
            Text itemDescription = Label("Selected Item Description", details, 41, 67, 453, 61, GardenArtAuthoring.Descriptions[0], 21, Muted, TextAnchor.UpperLeft);

            RectTransform shelf = Box("Item Shelf", gallery, 32, 737, 536, 240);
            Panel(shelf);
            Label("Shelf Title", shelf, 18, 8, 258, 35, "Items", 30, Ink);
            Label("Scroll Hint", shelf, 275, 9, 242, 35, "Scroll for more", 17, Muted, TextAnchor.MiddleRight);
            ScrollRect scroll = CreateScroll(shelf);

            RectTransform landing = Stretch("Collection Home", content);
            DrawSprite(Box("Home Display Board", landing, 78, 232, 444, 534),
                Theme("Panels/frame_panel_wood.png"));
            DrawSprite(Box("Home Strawberry", landing, 121, 323, 358, 358), catalog.GetItem(0).Icon);
            DrawSprite(Box("Home Chick", landing, 369, 564, 104, 166), Theme("Icons/loading_chick.png"));
            RibbonTitle(landing, 44, 96, 512, 138, 53);
            Button open = Action(Box("Open Gallery", landing, 143, 794, 314, 83),
                Theme("Buttons/btn_color_green.png"), "View items", 30);
            landing.gameObject.SetActive(false);

            AudioSource audio = root.GetComponent<AudioSource>();
            audio.playOnAwake = false;
            audio.spatialBlend = 0f;
            audio.volume = 0.43f;
            audio.clip = GardenArtAuthoring.SelectionSound();

            Wire(controller,
                "catalog", catalog, "tilePrefab", tile, "scroll", scroll,
                "previewCamera", previewCamera, "rotationPivot", orbit, "scalePivot", scalePivot,
                "title", itemTitle, "description", itemDescription, "itemAccent", accent,
                "resetButton", reset, "backButton", back, "openButton", open,
                "gallery", gallery.gameObject, "landing", landing.gameObject,
                "selectionFlash", flash, "selectionAudio", audio);

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new System.InvalidOperationException("Main could not be saved.");
            var sceneList = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            foreach (var entry in EditorBuildSettings.scenes)
                if (entry.path != ScenePath)
                    sceneList.Add(entry);
            sceneList.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = sceneList.ToArray();
            AssetDatabase.SaveAssets();

            Selection.activeGameObject = root;
            return "Main saved with " + catalog.Count + " items and default index " + catalog.DefaultIndex + ".";
        }

        private static ScrollRect CreateScroll(RectTransform shelf)
        {
            RectTransform scrollRoot = Box("Item Scroll View", shelf, 12, 52, 512, 174);
            ScrollRect scroll = scrollRoot.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 25f;

            RectTransform viewport = Box("Item Viewport", scrollRoot, 0, 0, 512, 146);
            Image viewportHit = Fill(viewport, new Color(1, 1, 1, 0), true);
            viewportHit.alphaHitTestMinimumThreshold = 0;
            viewport.gameObject.AddComponent<RectMask2D>();
            scroll.viewport = viewport;

            RectTransform grid = Box("Item Grid", viewport, 0, 0, 512, 146);
            GridLayoutGroup layout = grid.gameObject.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(160, 144);
            layout.spacing = new Vector2(16, 0);
            layout.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            layout.constraintCount = 1;
            layout.startAxis = GridLayoutGroup.Axis.Horizontal;
            layout.childAlignment = TextAnchor.MiddleLeft;
            ContentSizeFitter fitter = grid.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = grid;

            RectTransform track = Box("Scroll Position", scrollRoot, 4, 156, 504, 12);
            Rounded(track, ColorOf("E6C39C")).raycastTarget = true;
            RectTransform slider = Stretch("Sliding Area", track);
            RectTransform thumb = Stretch("Thumb", slider);
            Image thumbImage = Rounded(thumb, ColorOf("A56A3F"));
            Scrollbar scrollbar = track.gameObject.AddComponent<Scrollbar>();
            scrollbar.targetGraphic = thumbImage;
            scrollbar.handleRect = thumb;
            scrollbar.direction = Scrollbar.Direction.LeftToRight;
            scroll.horizontalScrollbar = scrollbar;
            scroll.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            return scroll;
        }

        private static ItemTile CreateTilePrefab()
        {
            RectTransform body = Box("Item Tile", null, 0, 0, 160, 144);
            Image background = Sliced(body, Theme("Buttons/btn_grid_item.png"), 4f);
            Button button = StyleButton(background);
            Image swatch = Rounded(Box("Item Swatch", body, 8, 7, 144, 94), ColorOf("F9DEDA"));
            Image icon = DrawSprite(Box("Item Icon", body, 27, 8, 106, 92), null);
            Image selected = Sliced(Box("Selected Highlight", body, 7, 105, 146, 31),
                Theme("Buttons/btn_grid_item_selected.png"), 6f);
            selected.enabled = false;
            Text label = Label("Item Name", body, 6, 104, 148, 32, "Items", 20, Ink, TextAnchor.MiddleCenter);
            ItemTile tile = body.gameObject.AddComponent<ItemTile>();
            Wire(tile, "button", button, "icon", icon, "swatch", swatch, "selection", selected, "title", label);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(body.gameObject, AssetRoot + "/Prefabs/UI/ItemTile.prefab");
            Object.DestroyImmediate(body.gameObject);
            return prefab.GetComponent<ItemTile>();
        }

        private static Camera CreateStudio(Transform parent, RenderTexture target, out Transform orbit, out Transform scalePivot)
        {
            var studio = new GameObject("Preview Studio");
            studio.transform.SetParent(parent, false);
            studio.transform.localPosition = new Vector3(28, 0, 0);
            studio.layer = GardenArtAuthoring.ModelLayer;
            orbit = new GameObject("Model Orbit").transform;
            orbit.SetParent(studio.transform, false);
            orbit.gameObject.layer = GardenArtAuthoring.ModelLayer;
            orbit.localPosition = new Vector3(0, 0.10f, 0);
            scalePivot = new GameObject("Model Scale").transform;
            scalePivot.SetParent(orbit, false);
            scalePivot.gameObject.layer = GardenArtAuthoring.ModelLayer;

            GardenArtAuthoring.Primitive(studio.transform, "Pedestal Base", PrimitiveType.Cylinder,
                new Vector3(0,-1.30f,0.01f), new Vector3(2.63f,0.16f,2.06f), "BC8F5D");
            GardenArtAuthoring.Primitive(studio.transform, "Pedestal Top", PrimitiveType.Cylinder,
                new Vector3(0,-1.15f,0.01f), new Vector3(2.69f,0.075f,2.13f), "E4C391");
            GardenArtAuthoring.Primitive(studio.transform, "Contact Shadow", PrimitiveType.Cylinder,
                new Vector3(0,-1.068f,-0.01f), new Vector3(1.27f,0.007f,0.81f), "C5A575");

            var cameraObject = new GameObject("Preview Camera", typeof(Camera));
            cameraObject.transform.SetParent(studio.transform, false);
            cameraObject.transform.localPosition = new Vector3(0, 1.55f, -7);
            cameraObject.transform.LookAt(studio.transform.position + Vector3.down * 0.17f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = ColorOf("EAF3C9");
            camera.orthographic = true;
            camera.orthographicSize = 1.72f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 20f;
            camera.cullingMask = 1 << GardenArtAuthoring.ModelLayer;
            camera.targetTexture = target;
            camera.allowHDR = false;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            return camera;
        }

        private static RenderTexture PreviewTexture()
        {
            string path = AssetRoot + "/Art/UI/PreviewTarget.renderTexture";
            RenderTexture target = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (target != null)
                return target;
            target = new RenderTexture(804, 612, 24, RenderTextureFormat.ARGB32)
            {
                antiAliasing = 4,
                filterMode = FilterMode.Bilinear,
                useMipMap = false
            };
            AssetDatabase.CreateAsset(target, path);
            return target;
        }

        private static RectTransform Box(string name, Transform parent, float x, float y, float width, float height)
        {
            RectTransform box = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            box.SetParent(parent, false);
            box.anchorMin = box.anchorMax = box.pivot = new Vector2(0, 1);
            box.anchoredPosition = new Vector2(x, -y);
            box.sizeDelta = new Vector2(width, height);
            return box;
        }

        private static RectTransform Stretch(string name, Transform parent)
        {
            RectTransform box = Box(name, parent, 0, 0, 0, 0);
            box.anchorMin = Vector2.zero;
            box.anchorMax = Vector2.one;
            box.offsetMin = box.offsetMax = Vector2.zero;
            return box;
        }

        private static Image Fill(RectTransform box, Color color, bool raycast)
        {
            Image image = box.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = raycast;
            return image;
        }

        private static Image Rounded(RectTransform box, Color color, Sprite sprite = null)
        {
            Image image = Fill(box, color, false);
            image.sprite = sprite == null ? round : sprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1.15f;
            return image;
        }

        private static Image DrawSprite(RectTransform box, Sprite sprite)
        {
            Image image = Fill(box, Color.white, false);
            image.sprite = sprite;
            image.preserveAspect = true;
            return image;
        }

        private static Sprite Theme(string relativePath)
        {
            string path = ThemePath + relativePath;
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            return sprite != null ? sprite : throw new System.InvalidOperationException("Missing Bubble-Bird sprite " + path);
        }

        private static Image Sliced(RectTransform box, Sprite sprite, float pixelDensity)
        {
            Image image = Fill(box, Color.white, false);
            image.sprite = sprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = pixelDensity;
            return image;
        }

        private static void Panel(RectTransform box) => Sliced(box, Theme("Panels/brown_cream.png"), 3f);

        private static void RibbonTitle(Transform parent, float x, float y, float width, float height, int fontSize)
        {
            DrawSprite(Box("Title Ribbon", parent, x, y, width, height), Theme("Panels/popup_ribbon.png"));
            Text title = Label("Screen Title", parent, x + 48f, y + height * 0.12f, width - 96f, height * 0.68f,
                "Garden Basket", fontSize, Cream, TextAnchor.MiddleCenter);
            OutlineText(title, 2f);
        }

        private static Button Action(RectTransform box, Sprite sprite, string caption = null, int fontSize = 0)
        {
            float width = box.sizeDelta.x;
            float height = box.sizeDelta.y;
            Image body = caption == null ? DrawSprite(box, sprite) : Sliced(box, sprite, sprite.rect.height / height);
            Button button = StyleButton(body);
            if (caption != null)
            {
                Text label = Label("Label", box, 0, 0, width, height * 0.92f, caption, fontSize, Cream, TextAnchor.MiddleCenter);
                OutlineText(label, 1.25f);
            }

            return button;
        }

        private static void OutlineText(Text label, float thickness)
        {
            Outline edge = label.gameObject.AddComponent<Outline>();
            edge.effectColor = ColorOf("633820");
            edge.effectDistance = new Vector2(thickness, -thickness);
        }

        private static Button StyleButton(Image graphic)
        {
            graphic.raycastTarget = true;
            Button button = graphic.gameObject.AddComponent<Button>();
            button.targetGraphic = graphic;
            button.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = ColorOf("FAF5E7"),
                pressedColor = ColorOf("D9CDB9"),
                selectedColor = ColorOf("FCF6E9"),
                disabledColor = ColorOf("D6D0C7"),
                colorMultiplier = 1,
                fadeDuration = 0.10f
            };
            return button;
        }

        private static Text Label(string name, Transform parent, float x, float y, float w, float h,
            string content, int size, Color color, TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            Text label = Box(name, parent, x, y, w, h).gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.text = content;
            label.color = color;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            return label;
        }

        private static Sprite RoundedSprite(string name, bool stroke)
        {
            string path = AssetRoot + "/Art/UI/" + name + ".asset";
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
                if (asset is Sprite found)
                    return found;
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
            };
            var pixels = new Color[size * size];
            const float radius = 18f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                Vector2 corner = new Vector2(Mathf.Abs(x + 0.5f - size / 2f), Mathf.Abs(y + 0.5f - size / 2f))
                    - Vector2.one * (size / 2f - radius - 1f);
                float edge = Vector2.Max(corner, Vector2.zero).magnitude
                    + Mathf.Min(Mathf.Max(corner.x, corner.y), 0f) - radius;
                float opacity = Mathf.Clamp01(0.5f - edge);
                if (stroke)
                    opacity *= Mathf.Clamp01(3.1f + edge);
                pixels[y * size + x] = new Color(1, 1, 1, opacity);
            }
            texture.SetPixels(pixels);
            texture.Apply();
            AssetDatabase.CreateAsset(texture, path);
            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, new Vector4(22,22,22,22));
            sprite.name = name;
            AssetDatabase.AddObjectToAsset(sprite, texture);
            return sprite;
        }

        private static void Wire(Object target, params object[] pairs)
        {
            var serialized = new SerializedObject(target);
            for (int i = 0; i < pairs.Length; i += 2)
                serialized.FindProperty((string)pairs[i]).objectReferenceValue = (Object)pairs[i + 1];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Color ColorOf(string hex) => GardenArtAuthoring.Tint(hex);
    }
}
