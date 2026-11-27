using Coffee.UIExtensions;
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
        private const string ThemePath = AssetRoot + "/Art/UI/";
        private static Sprite round;
        private static Sprite outline;
        private static Font font;
        private static readonly Vector2 DesignSize = new(350, 756);
        private static readonly Color Forest = ColorOf("1B5346");
        private static readonly Color Cream = ColorOf("FFF7ED");
        private static readonly Color Ink = ColorOf("274332");
        private static readonly Color Muted = ColorOf("748370");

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
            mainCamera.backgroundColor = Forest;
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
            Sprite forest = Theme("BG.png");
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
            safe.gameObject.AddComponent<PreviewSafeArea>();

            RectTransform gallery = Stretch("Item Gallery", content);
            RectTransform galleryHeader = Header(gallery, "Collection");
            RectTransform backBox = Box("Back Button", galleryHeader, 0, 0, 43, 46);
            backBox.anchorMin = backBox.anchorMax = new Vector2(1, 1);
            backBox.anchoredPosition = new Vector2(-54, -27);
            Button back = Action(backBox, Theme("btn_close.png"));

            RectTransform details = Box("Item Details", gallery, 19, 102, 312, 391);
            DrawSprite(details, Theme("panel_view.png"));
            RectTransform studio = Box("Preview Stage", gallery, 41, 154, 268, 250);
            Rounded(studio, Color.white);
            studio.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            DrawSprite(Box("Podium", studio, 67, 156, 132, 63), Theme("podium.png"));
            RectTransform rawFrame = Stretch("Live 3D Render", studio);
            RawImage raw = rawFrame.gameObject.AddComponent<RawImage>();
            raw.texture = target;
            raw.raycastTarget = true;
            Wire(rawFrame.gameObject.AddComponent<PreviewDragArea>(), "controller", controller);
            RectTransform flashFrame = Stretch("Selection Flash", studio);
            Image flashOutline = Rounded(flashFrame, ColorOf("FFE1AA"), outline);
            flashOutline.raycastTarget = false;
            CanvasGroup flash = flashFrame.gameObject.AddComponent<CanvasGroup>();
            flash.alpha = 0;
            flash.blocksRaycasts = false;
            flash.interactable = false;
            DrawSprite(Box("3D View Badge", gallery, 29, 111, 63, 22), Theme("3Dview.png"));
            Label("3D View Label", gallery, 29, 111, 63, 22, "3D view", 12, Ink, TextAnchor.MiddleCenter);
            Button reset = Action(Box("Reset Rotation", gallery, 243, 109, 79, 26), Theme("reset.png"), "Reset View", 12);
            DrawSprite(Box("Drag Hint Chip", studio, 59, 214, 150, 24), Theme("drag.png"));
            Label("Drag Hint", studio, 59, 214, 150, 24, "Drag to Rotate", 16, Ink, TextAnchor.MiddleCenter);

            Image accent = DrawSprite(Box("Item Accent", details, 10, 316, 4, 58), Theme("line_infor.png"));
            Text itemTitle = Label("Selected Item Title", details, 23, 315, 267, 30, "Strawberry", 20, Ink);
            Text itemDescription = Label("Selected Item Description", details, 23, 345, 267, 37, GardenArtAuthoring.Descriptions[0], 12, Muted, TextAnchor.UpperLeft);

            RectTransform shelf = Box("Item Shelf", gallery, 0, 519, 350, 237);
            CenteredArtwork("Shelf Artwork", shelf, 237, Theme("panel_item.png"));
            Text shelfTitle = Label("Shelf Title", shelf, 20, 0, 142, 32, "Items", 20, Cream);
            OutlineText(shelfTitle, 1.25f);
            Label("Scroll Hint", shelf, 173, 2, 157, 28, "Swipe to See More", 12, Cream, TextAnchor.MiddleRight);
            ScrollRect scroll = CreateScroll(shelf);

            RectTransform landing = Stretch("Collection Home", content);
            Header(landing, "Garden Basket");
            DrawSprite(Box("Home Display Board", landing, 19, 126, 312, 391), Theme("panel_view.png"));
            DrawSprite(Box("Home Podium", landing, 104, 340, 142, 68), Theme("podium.png"));
            DrawSprite(Box("Home Strawberry", landing, 52, 153, 246, 246), catalog.GetItem(0).Icon);
            Button open = Action(Box("Open Gallery", landing, 90, 557, 170, 54), Theme("reset.png"), "View Items", 22);
            landing.gameObject.SetActive(false);

            ConfigureSound(root);
            ConfigureLayout(root);
            ConfigureEffects(root);

            Wire(controller,
                "catalog", catalog, "tilePrefab", tile, "scroll", scroll,
                "previewCamera", previewCamera, "rotationPivot", orbit, "scalePivot", scalePivot,
                "title", itemTitle, "description", itemDescription, "itemAccent", accent,
                "resetButton", reset, "backButton", back, "openButton", open,
                "gallery", gallery.gameObject, "landing", landing.gameObject,
                "selectionFlash", flash);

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

        internal static void ConfigureSound(GameObject root)
        {
            AudioClip selectClip = GardenArtAuthoring.Sound("SFX_Item.ogg");
            AudioClip spinClip = GardenArtAuthoring.Sound("SFX_spinWheel.ogg");
            AudioClip musicClip = GardenArtAuthoring.Sound("bg music final.ogg");

            AudioSource selection = root.GetComponent<AudioSource>();
            AudioSource rotation = ChildAudio(root.transform, "Rotation Audio");
            AudioSource music = ChildAudio(root.transform, "Music Audio");

            SetSound(selection, selectClip, 0.52f);
            SetSound(rotation, spinClip, 0.32f);
            SetSound(music, musicClip, 0.18f, loop: true);
            Wire(root.GetComponent<ItemPreviewController>(), "selectionAudio", selection, "rotationAudio", rotation);
        }

        internal static void ConfigureEffects(GameObject root)
        {
            Transform gallery = root.transform.Find("Gallery Canvas/Safe Area/Portrait Layout/Item Gallery");
            Transform stage = gallery.Find("Preview Panel/Preview Stage");
            Transform shelf = gallery.Find("Item Shelf");
            UIParticle pick = PlaceEffect("VFX_PickItem", shelf, new Vector2(0, 9), 28f);
            UIParticle item = PlaceEffect("VFX_Item3D", stage, new Vector2(0, 35), 39f);
            UIParticle table = PlaceEffect("VFX_Table", stage, new Vector2(-1, -61), 40f);

            table.rectTransform.SetSiblingIndex(stage.Find("Podium").GetSiblingIndex() + 1);
            item.rectTransform.SetSiblingIndex(stage.Find("Live 3D Render").GetSiblingIndex() + 1);

            var effects = root.GetComponent<ItemPreviewVfx>();
            if (effects == null)
                effects = root.AddComponent<ItemPreviewVfx>();
            Wire(effects, "pickItem", pick, "item3D", item, "table", table);
            Wire(root.GetComponent<ItemPreviewController>(), "effects", effects);
        }

        private static UIParticle PlaceEffect(string name, Transform parent, Vector2 position, float scale)
        {
            string path = AssetRoot + "/Effects/Prefabs/UI_UX_HOME/" + name + ".prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null || !prefab.TryGetComponent<UIParticle>(out _))
                throw new System.InvalidOperationException("The particle prefab is missing at " + path);

            Transform existing = parent.Find(name);
            var instance = existing != null ? existing.gameObject : (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            UIParticle effect = instance.GetComponent<UIParticle>();
            RectTransform rect = effect.rectTransform;
            rect.anchoredPosition3D = position;
            rect.localScale = Vector3.one;
            effect.scale = scale;
            instance.SetActive(false);
            // The artist prefabs use a non-emitting root particle system as a container.
            if (instance.TryGetComponent(out ParticleSystem container) && !container.emission.enabled)
                effect.particles.Remove(container);
            PrefabUtility.RecordPrefabInstancePropertyModifications(rect);
            PrefabUtility.RecordPrefabInstancePropertyModifications(effect);
            PrefabUtility.RecordPrefabInstancePropertyModifications(instance);
            return effect;
        }

        internal static void ConfigureLayout(GameObject root)
        {
            Transform safe = root.transform.Find("Gallery Canvas/Safe Area");
            Transform content = safe.Find("Portrait Layout");
            Transform gallery = content.Find("Item Gallery");
            Transform home = content.Find("Collection Home");
            RectTransform preview = GroupBody(gallery, "Preview Panel", 92f, 411f,
                "Item Details", "Preview Stage", "3D View Badge", "3D View Label", "Reset Rotation");
            RectTransform homeContent = GroupBody(home, "Home Content", 100f, 515f,
                "Home Display Board", "Home Podium", "Home Strawberry", "Open Gallery");
            AlignLabel(gallery, "Screen Title", 0.5f);
            AlignLabel(home, "Screen Title", 0.5f);
            Transform shelf = gallery.Find("Item Shelf");
            AlignLabel(shelf, "Scroll Hint", 1f);
            Transform scroll = shelf.Find("Item Scroll View");
            var layout = new SerializedObject(safe.GetComponent<PreviewSafeArea>());
            SerializedProperty artwork = layout.FindProperty("edgeArtwork");
            artwork.arraySize = 3;
            artwork.GetArrayElementAtIndex(0).objectReferenceValue = gallery.Find("Header");
            artwork.GetArrayElementAtIndex(1).objectReferenceValue = shelf.Find("Shelf Artwork");
            artwork.GetArrayElementAtIndex(2).objectReferenceValue = home.Find("Header");
            layout.ApplyModifiedPropertiesWithoutUndo();
            Wire(safe.GetComponent<PreviewSafeArea>(), "content", content,
                "previewPanel", preview, "homeContent", homeContent, "shelf", shelf,
                "shelfScroll", scroll,
                "shelfViewport", scroll.Find("Item Viewport"), "shelfTrack", scroll.Find("Scroll Position"));
        }

        private static RectTransform GroupBody(Transform parent, string name, float top, float height, params string[] children)
        {
            if (parent.Find(name) is RectTransform existing)
                return existing;

            RectTransform panel = Box(name, parent, 0f, top, DesignSize.x, height);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 1f);
            panel.anchoredPosition = new Vector2(0f, -top);
            foreach (string childName in children)
            {
                var child = (RectTransform)parent.Find(childName);
                Vector2 position = child.anchoredPosition;
                child.SetParent(panel, false);
                child.anchoredPosition = position + Vector2.up * top;
            }
            return panel;
        }

        private static void AlignLabel(Transform parent, string name, float horizontalAnchor)
        {
            var label = (RectTransform)parent.Find(name);
            if (Mathf.Approximately(label.anchorMin.x, horizontalAnchor))
                return;

            Vector2 position = label.anchoredPosition;
            label.anchorMin = label.anchorMax = new Vector2(horizontalAnchor, 1f);
            label.anchoredPosition = position - Vector2.right * (DesignSize.x * horizontalAnchor);
        }

        private static AudioSource ChildAudio(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child == null)
            {
                child = new GameObject(name).transform;
                child.SetParent(parent, false);
            }

            AudioSource source = child.GetComponent<AudioSource>();
            return source != null ? source : child.gameObject.AddComponent<AudioSource>();
        }

        private static void SetSound(AudioSource source, AudioClip clip, float volume, bool loop = false)
        {
            source.clip = clip;
            source.spatialBlend = 0f;
            source.volume = volume;
            source.loop = loop;
            source.playOnAwake = loop;
            EditorUtility.SetDirty(source);
        }

        private static ScrollRect CreateScroll(RectTransform shelf)
        {
            RectTransform scrollRoot = Box("Item Scroll View", shelf, 19, 34, 312, 162);
            ScrollRect scroll = scrollRoot.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 25f;

            RectTransform viewport = Box("Item Viewport", scrollRoot, 0, 0, 312, 139);
            Image viewportHit = Fill(viewport, new Color(1, 1, 1, 0), true);
            viewportHit.alphaHitTestMinimumThreshold = 0;
            viewport.gameObject.AddComponent<RectMask2D>();
            scroll.viewport = viewport;

            RectTransform grid = Box("Item Grid", viewport, 0, 0, 312, 139);
            GridLayoutGroup layout = grid.gameObject.AddComponent<GridLayoutGroup>();
            layout.cellSize = new Vector2(104, 137);
            layout.spacing = Vector2.zero;
            layout.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            layout.constraintCount = 1;
            layout.startAxis = GridLayoutGroup.Axis.Horizontal;
            layout.childAlignment = TextAnchor.MiddleLeft;
            ContentSizeFitter fitter = grid.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.content = grid;

            RectTransform track = Box("Scroll Position", scrollRoot, 6, 154, 301, 7);
            Rounded(track, ColorOf("903C25")).raycastTarget = true;
            RectTransform slider = Stretch("Sliding Area", track);
            RectTransform thumb = Stretch("Thumb", slider);
            Image thumbImage = Rounded(thumb, ColorOf("FFE8D4"));
            Scrollbar scrollbar = track.gameObject.AddComponent<Scrollbar>();
            scrollbar.targetGraphic = thumbImage;
            scrollbar.handleRect = thumb;
            scrollbar.direction = Scrollbar.Direction.LeftToRight;
            scroll.horizontalScrollbar = scrollbar;
            scroll.horizontalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            ConfigureScrollbar(scroll);
            return scroll;
        }

        internal static void ConfigureScrollbar(ScrollRect scroll)
        {
            Scrollbar scrollbar = scroll.horizontalScrollbar;
            Image track = scrollbar.GetComponent<Image>();
            var thumb = (Image)scrollbar.targetGraphic;
            // Size the nine-slice borders from the track height to keep the corners proportional.
            float pixelsPerUnit = track.sprite.rect.height / track.rectTransform.rect.height;
            track.pixelsPerUnitMultiplier = pixelsPerUnit;
            thumb.pixelsPerUnitMultiplier = pixelsPerUnit;

            if (!scroll.TryGetComponent<ItemShelfScrollbar>(out _))
                scroll.gameObject.AddComponent<ItemShelfScrollbar>();
        }

        private static ItemTile CreateTilePrefab()
        {
            RectTransform body = Box("Item Tile", null, 0, 0, 104, 137);
            Button button = StyleButton(Fill(body, Color.clear, true));
            Image normal = DrawSprite(Box("Regular Panel", body, 6, 13, 92, 119), Theme("panel_regular.png"));
            Image selected = DrawSprite(Box("Selected Panel", body, 0, 1, 104, 135), Theme("panel_selected.png"));
            selected.enabled = false;
            button.targetGraphic = normal;
            Image icon = DrawSprite(Box("Item Icon", body, 23, 30, 58, 58), null);
            icon.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            icon.rectTransform.anchoredPosition = new Vector2(52, -59);
            Text label = Label("Item Name", body, 3, 104, 98, 26, "Items", 13, Ink, TextAnchor.MiddleCenter);
            ItemTile tile = body.gameObject.AddComponent<ItemTile>();
            Wire(tile, "button", button, "icon", icon, "normal", normal, "selection", selected, "title", label);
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

            var cameraObject = new GameObject("Preview Camera", typeof(Camera));
            cameraObject.transform.SetParent(studio.transform, false);
            cameraObject.transform.localPosition = new Vector3(0, 1.55f, -7);
            cameraObject.transform.LookAt(studio.transform.position + Vector3.down * 0.38f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.clear;
            camera.orthographic = true;
            camera.orthographicSize = 1.64f;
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
            const int width = 804;
            const int height = 750;
            RenderTexture target = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (target != null)
            {
                if (target.width != width || target.height != height)
                {
                    target.Release();
                    target.width = width;
                    target.height = height;
                    EditorUtility.SetDirty(target);
                }

                return target;
            }
            target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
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
            return sprite != null ? sprite : throw new System.InvalidOperationException("Missing collection sprite " + path);
        }

        private static RectTransform Header(Transform parent, string caption)
        {
            RectTransform art = CenteredArtwork("Header", parent, 87, Theme("Header.png"));
            Text title = Label("Screen Title", parent, 50, 25, 250, 52,
                caption, 32, Color.white, TextAnchor.MiddleCenter);
            OutlineText(title, 2f);
            return art;
        }

        private static RectTransform CenteredArtwork(string name, Transform parent, float height, Sprite sprite)
        {
            RectTransform box = Box(name, parent, 0, 0, DesignSize.x, height);
            box.anchorMin = box.anchorMax = box.pivot = new Vector2(0.5f, 1f);
            box.anchoredPosition = Vector2.zero;
            DrawSprite(box, sprite).preserveAspect = false;
            return box;
        }

        private static Button Action(RectTransform box, Sprite sprite, string caption = null, int fontSize = 0)
        {
            float width = box.sizeDelta.x;
            float height = box.sizeDelta.y;
            Image body = DrawSprite(box, sprite);
            Button button = StyleButton(body);
            if (caption != null)
                Label("Label", box, 0, 0, width, height, caption, fontSize, Ink, TextAnchor.MiddleCenter);

            return button;
        }

        private static void OutlineText(Text label, float thickness)
        {
            Outline edge = label.gameObject.AddComponent<Outline>();
            edge.effectColor = ColorOf("6F2C20");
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
