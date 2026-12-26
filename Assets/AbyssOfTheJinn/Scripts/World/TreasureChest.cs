using UnityEngine;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.Player;
using AbyssOfTheJinn.UI;

namespace AbyssOfTheJinn.World
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class TreasureChest : MonoBehaviour
    {
        public GameLevelManager levelManager;

        private bool _triggered;
        private Vector3 _baseScale;

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        private void Update()
        {
            if (_triggered) return;
            float pulse = 1f + Mathf.Sin(Time.time * 3.5f) * 0.06f;
            transform.localScale = _baseScale * pulse;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered) return;
            if (other.GetComponent<DiverController>() == null) return;

            _triggered = true;
            AudioManager.Instance?.PlayJinnSummon();
            VfxSpawner.SpawnBurst(transform.position + Vector3.up * 0.5f, new Color(0.35f, 0.98f, 0.88f), 28, 5.2f, 0.24f, -0.4f);
            VfxSpawner.SpawnBurst(transform.position + Vector3.up * 0.5f, new Color(1f, 0.82f, 0.22f), 20, 4.4f, 0.20f, -0.3f);
            CameraFollow2D.TriggerShake(0.28f, 0.20f);
            levelManager?.StartJinnTrial();
        }
        public void UnlockTreasureAndSpawnReward()
        {
            VfxSpawner.SpawnBurst(transform.position + Vector3.up * 0.6f, new Color(1f, 0.84f, 0.20f), 36, 6.0f, 0.24f, -0.25f);
            VfxSpawner.SpawnBurst(transform.position + Vector3.up * 0.6f, new Color(0.32f, 0.96f, 1f), 26, 5.2f, 0.20f, -0.35f);
            CameraFollow2D.TriggerShake(0.28f, 0.22f);

            Vector2[] offsets =
            {
                new Vector2(-2.2f, 1.4f),
                new Vector2(-1.0f, 2.4f),
                new Vector2(0.3f, 2.8f),
                new Vector2(1.6f, 2.2f),
                new Vector2(2.6f, 1.2f)
            };

            foreach (var off in offsets)
            {
                var coinGo = new GameObject("TreasureBonusCoin", typeof(SpriteRenderer), typeof(CircleCollider2D), typeof(GoldCoin));
                coinGo.transform.position = transform.position + (Vector3)off;
                coinGo.GetComponent<SpriteRenderer>().sortingOrder = 8;
                var col = coinGo.GetComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.5f;
                var gc = coinGo.GetComponent<GoldCoin>();
                gc.levelManager = levelManager;
                gc.goldValue = 100;
            }

            var portalGo = new GameObject("EscapePortal", typeof(SpriteRenderer), typeof(CircleCollider2D), typeof(EscapePortal));
            portalGo.transform.position = transform.position + new Vector3(0.2f, 4.0f, 0f);
            portalGo.GetComponent<SpriteRenderer>().sortingOrder = 9;
            var pCol = portalGo.GetComponent<CircleCollider2D>();
            pCol.isTrigger = true;
            pCol.radius = 1.1f;
            portalGo.GetComponent<EscapePortal>().levelManager = levelManager;
        }
    }
}
