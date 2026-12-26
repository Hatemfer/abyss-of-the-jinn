using UnityEngine;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.Player;
using AbyssOfTheJinn.UI;

namespace AbyssOfTheJinn.World
{
    public enum HazardKind
    {
        Jellyfish = 0,
        Shark = 1,
        SeaMine = 2,
        Anglerfish = 3
    }

    [RequireComponent(typeof(BoxCollider2D))]
    public class SeaHazard : MonoBehaviour
    {
        public HazardKind kind = HazardKind.Jellyfish;
        public GameLevelManager levelManager;
        public Transform diverTarget;
        public float patrolRange = 2.6f;
        public float baseSpeed = 2.2f;
        public float oxygenDamage = 22f;

        private Vector3 _origin;
        private SpriteRenderer _sr;
        private int _dir = 1;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _origin = transform.position;
        }

        private void Update()
        {
            if (levelManager != null && levelManager.IsFrozen) return;

            float speed = baseSpeed * GameSettings.GetHazardSpeedMultiplier();

            switch (kind)
            {
                case HazardKind.Jellyfish:
                {
                    float yOffset = Mathf.Sin(Time.time * speed + _origin.x) * patrolRange;
                    transform.position = _origin + new Vector3(0f, yOffset, 0f);
                    break;
                }
                case HazardKind.Shark:
                {
                    Vector3 p = transform.position;
                    p.x += _dir * speed * Time.deltaTime;
                    if (p.x >= _origin.x + patrolRange) { p.x = _origin.x + patrolRange; _dir = -1; }
                    else if (p.x <= _origin.x - patrolRange) { p.x = _origin.x - patrolRange; _dir = 1; }
                    p.y = _origin.y + Mathf.Sin(Time.time * 2.5f) * 0.2f;
                    transform.position = p;
                    if (_sr != null) _sr.flipX = _dir < 0;
                    break;
                }
                case HazardKind.SeaMine:
                {
                    float yBob = Mathf.Sin(Time.time * 1.8f + _origin.x) * 0.35f;
                    transform.position = _origin + new Vector3(0f, yBob, 0f);
                    float pulse = 1f + Mathf.Sin(Time.time * 6.5f) * 0.06f;
                    transform.localScale = new Vector3(pulse, pulse, 1f);
                    break;
                }
                case HazardKind.Anglerfish:
                {
                    if (diverTarget != null && Vector2.Distance(transform.position, diverTarget.position) < 6.5f)
                    {
                        Vector3 dir = (diverTarget.position - transform.position).normalized;
                        transform.position += dir * (speed * 1.15f) * Time.deltaTime;
                        if (_sr != null) _sr.flipX = dir.x < 0f;
                    }
                    else
                    {
                        Vector3 p = transform.position;
                        p.x += _dir * (speed * 0.65f) * Time.deltaTime;
                        if (p.x >= _origin.x + patrolRange) { p.x = _origin.x + patrolRange; _dir = -1; }
                        else if (p.x <= _origin.x - patrolRange) { p.x = _origin.x - patrolRange; _dir = 1; }
                        p.y = Mathf.Lerp(p.y, _origin.y + Mathf.Sin(Time.time * 3f) * 0.4f, Time.deltaTime * 3f);
                        transform.position = p;
                        if (_sr != null) _sr.flipX = _dir < 0;
                    }
                    break;
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var diver = other.GetComponent<DiverController>();
            if (diver == null) return;

            if (kind == HazardKind.SeaMine)
            {
                VfxSpawner.SpawnBurst(transform.position, new Color(1f, 0.42f, 0.12f), 32, 6.2f, 0.25f, -0.15f);
                CameraFollow2D.TriggerShake(0.35f, 0.34f);
                diver.ApplyHazardHit(transform.position, oxygenDamage);
                Destroy(gameObject);
            }
            else
            {
                diver.ApplyHazardHit(transform.position, oxygenDamage);
            }
        }
    }
}
