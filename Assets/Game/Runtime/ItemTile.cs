using System;
using UnityEngine;
using UnityEngine.UI;

namespace GardenPreview
{
    public sealed class ItemTile : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private Image swatch;
        [SerializeField] private Image selection;
        [SerializeField] private Text title;

        public void Bind(ItemEntry item, int index, Action<int> select)
        {
            icon.sprite = item.Icon;
            icon.enabled = item.Icon != null;
            swatch.color = item.Accent;
            title.text = item.Title;
            button.onClick.AddListener(() => select(index));
        }

        public void SetSelected(bool selected)
        {
            selection.enabled = selected;
            title.color = selected ? new Color32(43, 66, 43, 255) : new Color32(94, 101, 83, 255);
        }
    }
}
