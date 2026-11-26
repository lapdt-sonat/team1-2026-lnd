using System;
using UnityEngine;

namespace GardenPreview
{
    [CreateAssetMenu(fileName = "ItemCatalog", menuName = "Garden Preview/Item Catalog")]
    public sealed class ItemCatalog : ScriptableObject
    {
        [SerializeField, Min(0)] private int defaultIndex;
        [SerializeField] private ItemEntry[] items = Array.Empty<ItemEntry>();

        public int Count => items.Length;
        public int DefaultIndex => defaultIndex;

        public ItemEntry GetItem(int index) => index >= 0 && index < items.Length ? items[index] : null;
    }

    [Serializable]
    public sealed class ItemEntry
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField, TextArea(2, 3)] private string description;
        [SerializeField] private GameObject prefab;
        [SerializeField] private Sprite icon;
        [SerializeField] private Color accent = Color.white;

        public string Id => id;
        public string Title => title;
        public string Description => description;
        public GameObject Prefab => prefab;
        public Sprite Icon => icon;
        public Color Accent => accent;
    }
}
