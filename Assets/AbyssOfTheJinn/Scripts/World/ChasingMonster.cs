using UnityEngine;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.Player;
using AbyssOfTheJinn.UI;

namespace AbyssOfTheJinn.World
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class ChasingMonster : MonoBehaviour
    {
        public Transform diverTarget;
        public GameLevelManager levelManager;
        public float chaseSpeed = 2.8f;
        public float verticalTrackSpeed = 2.4f;
        public float maxDistanceBehind = 11.5f;

        private float _roarTimer;

        private void Update()
        {
            if (levelManager != null && levelManager.IsFrozen) return;
            if (diverTarget == null) return;

            float speed = chaseSpeed * GameSettings.GetHazardSpeedMultiplier();
            Vector3 pos = transform.position;

            float distBehind = diverTarget.position.x - pos.x;
            float effectiveSpeed = distBehind > maxDistanceBehind ? speed * 1.45f : speed;
            pos.x += effectiveSpeed * Time.deltaTime;

            float targetY = diverTarget.position.y + Mathf.Sin(Time.time * 2.8f) * 0.35f;
            pos.y = Mathf.Lerp(pos.y, targetY, Time.deltaTime * verticalTrackSpeed);
            transform.position = pos;

            if (distBehind < 5.5f && distBehind > 0f)
            {
                _roarTimer -= Time.deltaTime;
                if (_roarTimer <= 0f)
                {
                    _roarTimer = 0.55f;
                    CameraFollow2D.TriggerShake(0.14f, 0.08f);
                    VfxSpawner.SpawnBurst(pos + Vector3.right * 1.4f, new Color(1f, 0.35f, 0.25f, 0.7f), 6, 2.2f, 0.16f, -0.3f);
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (levelManager == null || levelManager.IsFrozen) return;
            if (other.GetComponent<DiverController>() == null) return;

            CameraFollow2D.TriggerShake(0.40f, 0.38f);
            VfxSpawner.SpawnBurst(other.transform.position, new Color(1f, 0.22f, 0.25f), 26, 5.5f, 0.22f, 0f);
            levelManager.TriggerMonsterGameOver();
        }
    }
}
