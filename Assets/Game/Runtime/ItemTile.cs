using System;
using UnityEngine;
using UnityEngine.UI;

namespace GardenPreview
{
    public sealed class ItemTile : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private Image normal;
        [SerializeField] private Image selection;
        [SerializeField] private Text title;

        public void Bind(ItemEntry item, int index, Action<int> select)
        {
            icon.sprite = item.Icon;
            icon.enabled = item.Icon != null;
            title.text = item.Title;
            button.onClick.AddListener(() => select(index));
        }

        public void SetSelected(bool selected)
        {
            normal.enabled = !selected;
            selection.enabled = selected;
            icon.rectTransform.localScale = Vector3.one * (selected ? 1.16f : 1f);
        }
    }
}
