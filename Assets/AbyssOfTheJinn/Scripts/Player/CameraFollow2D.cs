using UnityEngine;

namespace AbyssOfTheJinn.Player
{
    public class CameraFollow2D : MonoBehaviour
    {
        public static CameraFollow2D Instance { get; private set; }

        public Transform target;
        public Transform backgroundParallax;
        public float smoothSpeed = 5.5f;
        public float minX = 0f;
        public float maxX = 40f;

        private float _shakeTimer;
        private float _shakeMag;

        private void Awake() => Instance = this;

        public static void TriggerShake(float duration, float magnitude)
        {
            if (Instance == null) return;
            Instance._shakeTimer = Mathf.Max(Instance._shakeTimer, duration);
            Instance._shakeMag = Mathf.Max(Instance._shakeMag, magnitude);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            float targetX = Mathf.Clamp(target.position.x + 1.5f, minX, maxX);
            Vector3 pos = Vector3.Lerp(transform.position, new Vector3(targetX, 0f, -10f), Time.deltaTime * smoothSpeed);

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                pos.x += Random.Range(-_shakeMag, _shakeMag);
                pos.y += Random.Range(-_shakeMag, _shakeMag);
            }

            transform.position = pos;

            if (backgroundParallax != null)
            {
                float drift = Mathf.Clamp((pos.x - minX) * -0.045f, -2.0f, 2.0f);
                backgroundParallax.position = new Vector3(pos.x + drift, pos.y, 10f);
            }
        }
    }
}
