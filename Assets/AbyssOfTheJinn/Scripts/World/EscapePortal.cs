using UnityEngine;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.Player;
using AbyssOfTheJinn.UI;

namespace AbyssOfTheJinn.World
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class EscapePortal : MonoBehaviour
    {
        public GameLevelManager levelManager;
        private bool _entered;

        private void Awake()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite == null)
                sr.sprite = CreatePortalSprite();
        }

        private void Update()
        {
            transform.Rotate(0f, 0f, -90f * Time.deltaTime);
            float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.1f;
            transform.localScale = new Vector3(pulse, pulse, 1f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_entered) return;
            if (other.GetComponent<DiverController>() == null) return;

            _entered = true;
            VfxSpawner.SpawnBurst(transform.position, new Color(1f, 0.85f, 0.25f), 28, 5.5f, 0.22f, -0.3f);
            levelManager?.FinishDepthVictory();
        }

        private static Sprite CreatePortalSprite()
        {
            int s = 128;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            Color gold = new Color(1f, 0.82f, 0.22f);
            Color cyan = new Color(0.32f, 0.96f, 1f);

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = (x - 64f) / 58f;
                    float dy = (y - 64f) / 58f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d < 1f)
                    {
                        float angle = Mathf.Atan2(dy, dx);
                        float swirl = 0.5f + 0.5f * Mathf.Sin(angle * 4f + d * 10f);
                        Color c = Color.Lerp(cyan, gold, swirl);
                        c = Color.Lerp(c, Color.white, Mathf.Pow(1f - d, 2.2f));
                        c.a = Mathf.Clamp01((1f - d) * 2.4f);
                        tex.SetPixel(x, y, c);
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 58f, 0, SpriteMeshType.FullRect);
        }
    }
}
