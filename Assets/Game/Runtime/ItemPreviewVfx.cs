using Coffee.UIExtensions;
using UnityEngine;

namespace GardenPreview
{
    public sealed class ItemPreviewVfx : MonoBehaviour
    {
        [SerializeField] private UIParticle pickItem;
        [SerializeField] private UIParticle item3D;
        [SerializeField] private UIParticle table;

        private void Awake()
        {
            Prepare(pickItem);
            Prepare(item3D);
            Prepare(table);
        }

        public void PlayPick(Transform tile)
        {
            RectTransform rect = pickItem.rectTransform;
            if (rect.parent != tile)
            {
                Vector3 offset = rect.anchoredPosition3D;
                rect.SetParent(tile, false);
                rect.anchoredPosition3D = offset;
                rect.SetAsLastSibling();
            }

            Restart(pickItem);
        }

        public void PlayAppearance()
        {
            Restart(item3D);
            PlayTable();
        }

        public void PlayTable() => Restart(table);

        public void Hide()
        {
            pickItem.gameObject.SetActive(false);
            item3D.gameObject.SetActive(false);
            table.gameObject.SetActive(false);
        }

        private static void Prepare(UIParticle effect)
        {
            effect.gameObject.SetActive(false);
            foreach (ParticleSystem system in effect.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = system.main;
                main.playOnAwake = false;
                main.loop = false;
            }
        }

        private static void Restart(UIParticle effect)
        {
            effect.gameObject.SetActive(true);
            effect.Play();
        }
    }
}
