using UnityEngine;

namespace AbyssOfTheJinn.Core
{
    public static class SpriteGenerator
    {
        public static Sprite CreateFlashlightBeamSprite()
        {
            int w = 160, h = 96;
            var tex = NewTex(w, h);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float progress = (float)x / w;
                    float halfHeight = Mathf.Lerp(4f, h * 0.48f, progress);
                    float dy = Mathf.Abs(y - h * 0.5f);
                    if (dy <= halfHeight)
                    {
                        float edgeSoft = 1f - (dy / Mathf.Max(1f, halfHeight));
                        float distFade = 1f - progress;
                        float alpha = edgeSoft * distFade * 0.42f;
                        tex.SetPixel(x, y, new Color(1f, 0.96f, 0.72f, alpha));
                    }
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0f, 0.5f), 40f, 0, SpriteMeshType.FullRect);
        }

        public static Sprite CreateGoldCoinSprite()
        {
            int s = 56;
            var tex = NewTex(s, s);
            Color edge = new Color(0.70f, 0.45f, 0.06f);
            Color gold = new Color(0.98f, 0.80f, 0.18f);
            Color shine = new Color(1f, 0.96f, 0.68f);

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(28, 28));
                    if (d < 22f)
                    {
                        if (d > 18f) tex.SetPixel(x, y, edge);
                        else if (d < 10f && x < 28 && y > 28) tex.SetPixel(x, y, shine);
                        else tex.SetPixel(x, y, gold);
                    }
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f, 0, SpriteMeshType.FullRect);
        }

        public static Sprite CreateBubbleSprite()
        {
            int s = 64;
            var tex = NewTex(s, s);

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(32, 32));
                    if (d < 26f)
                    {
                        if (d > 21f) tex.SetPixel(x, y, new Color(0.55f, 0.95f, 1f, 0.90f));
                        else if (Vector2.Distance(new Vector2(x, y), new Vector2(22, 42)) < 6f)
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.95f));
                        else tex.SetPixel(x, y, new Color(0.35f, 0.85f, 1f, 0.35f));
                    }
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f, 0, SpriteMeshType.FullRect);
        }

        private static Texture2D NewTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            Color clear = new Color(0, 0, 0, 0);
            var pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;
            tex.SetPixels(pixels);
            return tex;
        }
    }
}
