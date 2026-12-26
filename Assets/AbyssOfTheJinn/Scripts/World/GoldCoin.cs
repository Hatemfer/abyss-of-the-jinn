using UnityEngine;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.Player;
using AbyssOfTheJinn.UI;

namespace AbyssOfTheJinn.World
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class GoldCoin : MonoBehaviour
    {
        public GameLevelManager levelManager;
        public int goldValue = 50;

        private Vector3 _basePos;

        private void Awake()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite == null)
                sr.sprite = SpriteGenerator.CreateGoldCoinSprite();
            _basePos = transform.position;
        }

        private void Update()
        {
            transform.position = _basePos + new Vector3(0f, Mathf.Sin(Time.time * 3.2f + _basePos.x) * 0.15f, 0f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<DiverController>() == null) return;

            AudioManager.Instance?.PlayCoin();
            VfxSpawner.SpawnBurst(transform.position, new Color(1f, 0.85f, 0.22f), 12, 3.6f, 0.14f, -0.1f);
            levelManager?.AddGold(goldValue);
            Destroy(gameObject);
        }
    }
}
