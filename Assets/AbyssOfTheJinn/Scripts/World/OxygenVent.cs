using UnityEngine;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.Player;
using AbyssOfTheJinn.UI;

namespace AbyssOfTheJinn.World
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class OxygenVent : MonoBehaviour
    {
        public GameLevelManager levelManager;
        public float oxygenAmount = 35f;
        public float respawnCooldown = 6f;

        private SpriteRenderer _sr;
        private CircleCollider2D _col;
        private Vector3 _basePos;
        private float _cooldownTimer;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _col = GetComponent<CircleCollider2D>();
            if (_sr != null && _sr.sprite == null)
                _sr.sprite = SpriteGenerator.CreateBubbleSprite();
            _basePos = transform.position;
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer <= 0f)
                {
                    if (_sr) _sr.enabled = true;
                    if (_col) _col.enabled = true;
                }
                return;
            }

            float bob = Mathf.Sin(Time.time * 2.8f + _basePos.x) * 0.28f;
            transform.position = _basePos + new Vector3(0f, bob, 0f);
            float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.08f;
            transform.localScale = new Vector3(pulse, pulse, 1f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<DiverController>() == null) return;

            AudioManager.Instance?.PlayBubble();
            VfxSpawner.SpawnBurst(transform.position, new Color(0.55f, 0.96f, 1f), 14, 3.2f, 0.16f, -0.5f);
            levelManager?.ModifyOxygen(oxygenAmount);

            _cooldownTimer = respawnCooldown;
            if (_sr) _sr.enabled = false;
            if (_col) _col.enabled = false;
        }
    }
}
