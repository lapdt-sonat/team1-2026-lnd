using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace GardenPreview.Editor
{
    internal static class GardenArtAuthoring
    {
        internal const string AssetRoot = "Assets/game-assets";
        private const string GameRoot = "Assets/Game";
        internal const int ModelLayer = 30;
        internal static readonly string[] Ids = { "strawberry", "banana", "dragonfruit", "starfruit", "eggplant", "pineapple", "pumpkin" };
        internal static readonly string[] Titles = { "Strawberry", "Banana", "Dragon Fruit", "Starfruit", "Eggplant", "Pineapple", "Pumpkin" };
        internal static readonly string[] Descriptions =
        {
            "A bright red strawberry with tiny seeds and a leafy green top.",
            "A small bunch of ripe yellow bananas joined at the stem.",
            "A pink dragon fruit with green-tipped scales.",
            "A starfruit with five ridges along its length.",
            "A glossy purple eggplant with a green cap and stem.",
            "A ripe pineapple with a patterned rind and spiky green crown.",
            "A round orange pumpkin with deep ribs and a short stem."
        };
        private static readonly string[] Accents = { "F9DEDA", "F8ECC9", "F6DBEA", "E9EDC1", "EAE0EF", "F7E8BE", "F8DEC7" };
        private static readonly string[] MeshFiles =
        {
            "Strawberry_Whole_Top.asset", "Banana_Mini_Bunch.fbx", "Dragonfruit.asset", "Starfruit.asset",
            "Eggplant.fbx", "Pineapple_Ripe.fbx", "Pumpkin_01_Smoothed.asset"
        };
        private static readonly string[] TextureFiles =
        {
            "Strawberries.png", "Banana_Yellow.png", "Dragonfruit.png", "Starfruit.png", "Eggplant.png",
            "Pineapple_Ripe.png", "Pumpkin_01.png"
        };
        private static readonly Vector3[] PreviewAngles =
        {
            Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero,
            new(0, 0, 50), Vector3.zero, Vector3.zero
        };

        internal static Color Tint(string value)
        {
            if (ColorUtility.TryParseHtmlString("#" + value, out Color color))
                return color;
            throw new ArgumentException("Invalid color " + value);
        }

        internal static void Folder(string root, string relativePath)
        {
            string parent = root;
            foreach (string part in relativePath.Split('/'))
            {
                string path = parent + "/" + part;
                if (!AssetDatabase.IsValidFolder(path))
                    AssetDatabase.CreateFolder(parent, part);
                parent = path;
            }
        }

        internal static ItemCatalog CreateCatalog()
        {
            Folder(AssetRoot, "Art/Materials");
            Folder(AssetRoot, "Art/Icons");
            Folder(AssetRoot, "Art/Audio");
            Folder(AssetRoot, "Prefabs/Models");
            Folder(GameRoot, "Data");

            const string path = GameRoot + "/Data/ItemCatalog.asset";
            ItemCatalog catalog = AssetDatabase.LoadAssetAtPath<ItemCatalog>(path);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<ItemCatalog>();
                AssetDatabase.CreateAsset(catalog, path);
            }

            var data = new SerializedObject(catalog);
            data.FindProperty("defaultIndex").intValue = 0;
            SerializedProperty entries = data.FindProperty("items");
            entries.arraySize = Ids.Length;
            for (int index = 0; index < Ids.Length; index++)
            {
                string id = Ids[index];
                string prefabPath = AssetRoot + "/Prefabs/Models/" + id + ".prefab";
                string meshPath = AssetRoot + "/Art/Models/" + MeshFiles[index];
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                bool replaced = prefab == null || !UsesSourceMesh(prefab, meshPath);
                if (replaced)
                    prefab = SaveSourceModel(index, meshPath, prefabPath);

                string iconPath = AssetRoot + "/Art/Icons/" + id + ".png";
                Sprite icon = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
                if (replaced || icon == null)
                    icon = RenderIcon(prefab, iconPath);

                SerializedProperty entry = entries.GetArrayElementAtIndex(index);
                entry.FindPropertyRelative("id").stringValue = id;
                entry.FindPropertyRelative("title").stringValue = Titles[index];
                entry.FindPropertyRelative("description").stringValue = Descriptions[index];
                entry.FindPropertyRelative("prefab").objectReferenceValue = prefab;
                entry.FindPropertyRelative("icon").objectReferenceValue = icon;
                entry.FindPropertyRelative("accent").colorValue = Tint(Accents[index]);
            }
            data.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        internal static Material Toon(string color)
        {
            string path = AssetRoot + "/Art/Materials/Toon_" + color + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;
            material = new Material(Shader.Find("Garden Preview/Toon"));
            material.SetColor("_BaseColor", Tint(color));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static bool UsesSourceMesh(GameObject prefab, string meshPath)
        {
            foreach (MeshFilter filter in prefab.GetComponentsInChildren<MeshFilter>())
                if (AssetDatabase.GetAssetPath(filter.sharedMesh) == meshPath)
                    return true;
            return false;
        }

        private static GameObject SaveSourceModel(int index, string meshPath, string prefabPath)
        {
            Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (mesh == null)
                throw new InvalidOperationException("Missing Hole3D mesh " + meshPath);

            var root = new GameObject(Ids[index]) { layer = ModelLayer };
            try
            {
                var model = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer)) { layer = ModelLayer };
                model.transform.SetParent(root.transform, false);
                model.transform.localRotation = Quaternion.Euler(PreviewAngles[index]);
                model.GetComponent<MeshFilter>().sharedMesh = mesh;

                MeshRenderer renderer = model.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = SourceMaterial(index);
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;

                Bounds bounds = renderer.bounds;
                float scale = 1.2f / bounds.extents.magnitude;
                model.transform.localScale = Vector3.one * scale;
                model.transform.localPosition = -bounds.center * scale;
                return PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static Material SourceMaterial(int index)
        {
            string texturePath = AssetRoot + "/Art/Textures/" + TextureFiles[index];
            Texture texture = AssetDatabase.LoadAssetAtPath<Texture>(texturePath);
            if (texture == null)
                throw new InvalidOperationException("Missing Hole3D texture " + texturePath);

            string path = AssetRoot + "/Art/Materials/Hole3D_" + Ids[index] + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Garden Preview/Toon"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetTexture("_BaseMap", texture);
            EditorUtility.SetDirty(material);
            return material;
        }

        internal static GameObject Primitive(Transform parent, string name, PrimitiveType type, Vector3 position, Vector3 scale, string color)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.name = name;
            part.layer = ModelLayer;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            MeshRenderer renderer = part.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = Toon(color);
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return part;
        }

        private static Sprite RenderIcon(GameObject prefab, string path)
        {
            GameObject pivot = new GameObject("Icon Render Pivot");
            pivot.transform.position = new Vector3(48, 0, 0);
            GameObject target = Object.Instantiate(prefab, pivot.transform);
            var cameraObject = new GameObject("Icon Render Camera", typeof(Camera));
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.enabled = false;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.clear;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.orthographic = true;
            camera.cullingMask = 1 << ModelLayer;

            Bounds bounds = target.GetComponentInChildren<Renderer>().bounds;
            foreach (Renderer part in target.GetComponentsInChildren<Renderer>())
                bounds.Encapsulate(part.bounds);
            target.transform.position += pivot.transform.position - bounds.center;
            pivot.transform.rotation = Quaternion.Euler(6, -25, 0);
            camera.orthographicSize = Mathf.Max(0.5f, bounds.extents.magnitude * 1.02f);
            camera.transform.position = pivot.transform.position + new Vector3(0,0.75f,-7);
            camera.transform.LookAt(pivot.transform);

            var render = new RenderTexture(256, 256, 24, RenderTextureFormat.ARGB32);
            RenderTexture previous = RenderTexture.active;
            var image = new Texture2D(256, 256, TextureFormat.RGBA32, false);
            try
            {
                RenderPipeline.SubmitRenderRequest(camera, new UniversalRenderPipeline.SingleCameraRequest { destination = render });
                RenderTexture.active = render;
                image.ReadPixels(new Rect(0, 0, 256, 256), 0, 0);
                image.Apply();
                File.WriteAllBytes(path, image.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous;
                Object.DestroyImmediate(image);
                Object.DestroyImmediate(render);
                Object.DestroyImmediate(cameraObject);
                Object.DestroyImmediate(pivot);
            }

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        internal static AudioClip SelectionSound()
        {
            string path = AssetRoot + "/Art/Audio/Select.wav";
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip != null)
                return clip;

            const int sampleRate = 22050, sampleCount = 2426;
            using (var stream = new MemoryStream())
            {
                using (var wave = new BinaryWriter(stream))
                {
                    wave.Write(new[] { 'R', 'I', 'F', 'F' }); wave.Write(36 + sampleCount * 2);
                    wave.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' }); wave.Write(16);
                    wave.Write((short)1); wave.Write((short)1); wave.Write(sampleRate); wave.Write(sampleRate * 2);
                    wave.Write((short)2); wave.Write((short)16);
                    wave.Write(new[] { 'd', 'a', 't', 'a' }); wave.Write(sampleCount * 2);
                    for (int i = 0; i < sampleCount; i++)
                    {
                        float t = (float)i / sampleRate;
                        float env = Mathf.Min(1, t * 240) * Mathf.Exp(-t * 39);
                        float signal = Mathf.Sin(2 * Mathf.PI * 560 * t) + 0.36f * Mathf.Sin(2 * Mathf.PI * 840 * t);
                        wave.Write((short)(6500 * env * signal));
                    }
                    File.WriteAllBytes(path, stream.ToArray());
                }
            }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
    }
}
