using UnityEngine;

namespace AbyssOfTheJinn.Core
{
    public static class UISkinFactory
    {
        private static Sprite _panelSprite;
        private static Sprite _buttonSprite;

        public static Sprite GetPanelSprite()
        {
            if (_panelSprite == null)
                _panelSprite = CreateRoundedRect(96, 96, 22, 3, new Color(0.98f, 0.80f, 0.28f, 0.85f), true);
            return _panelSprite;
        }

        public static Sprite GetButtonSprite()
        {
            if (_buttonSprite == null)
                _buttonSprite = CreateRoundedRect(80, 64, 16, 2, new Color(1f, 0.92f, 0.65f, 0.55f), true);
            return _buttonSprite;
        }

        private static Sprite CreateRoundedRect(int w, int h, int radius, int borderThickness, Color borderColor, bool topSheen)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            float r = radius;
            for (int y = 0; y < h; y++)
            {
                float vGrad = (float)y / (h - 1);
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Max(0f, Mathf.Max(r - x, x - (w - 1 - r)));
                    float dy = Mathf.Max(0f, Mathf.Max(r - y, y - (h - 1 - r)));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist > r + 0.5f)
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                    else
                    {
                        float aa = Mathf.Clamp01((r + 0.5f) - dist);
                        bool isBorder = dist >= (r - borderThickness);

                        Color col;
                        if (isBorder)
                        {
                            col = borderColor;
                            col.a *= aa;
                        }
                        else
                        {
                            float shade = topSheen ? Mathf.Lerp(0.84f, 1.08f, vGrad) : 1f;
                            col = new Color(shade, shade, shade, aa);
                        }

                        tex.SetPixel(x, y, col);
                    }
                }
            }

            tex.Apply();
            Vector4 border = new Vector4(radius + 2, radius + 2, radius + 2, radius + 2);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, border);
        }
    }
}
