using UnityEngine;
using UnityEngine.UI;
using AbyssOfTheJinn.Core;

namespace AbyssOfTheJinn.UI
{
    [RequireComponent(typeof(Image))]
    public class UIPanelSkin : MonoBehaviour
    {
        private void Awake()
        {
            var img = GetComponent<Image>();
            if (img == null) return;
            img.sprite = UISkinFactory.GetPanelSprite();
            img.type = Image.Type.Sliced;
        }
    }
}
