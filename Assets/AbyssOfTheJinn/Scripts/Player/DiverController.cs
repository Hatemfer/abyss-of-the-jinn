using UnityEngine;
using AbyssOfTheJinn.Core;
using AbyssOfTheJinn.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace AbyssOfTheJinn.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class DiverController : MonoBehaviour
    {
        [Header("Swimming Physics")]
        public float swimSpeed = 6.8f;
        public float accelSmooth = 8f;
        public Vector2 minBounds = new Vector2(-6f, -4.4f);
        public Vector2 maxBounds = new Vector2(46f, 4.2f);

        [Header("References")]
        public GameLevelManager levelManager;

        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private Transform _beamTransform;

        private float _invincibleTimer;
        private float _bubbleTimer;
        private bool _facingRight = true;

        private bool _touchLeft, _touchRight, _touchUp, _touchDown;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();

            var col = GetComponent<BoxCollider2D>();
            col.size = new Vector2(1.70f, 0.72f);

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.linearDamping = 3.5f;

            var beamGo = new GameObject("FlashlightBeam", typeof(SpriteRenderer));
            beamGo.transform.SetParent(transform, false);
            beamGo.transform.localPosition = new Vector3(1.02f, -0.04f, 0f);
            var beamSr = beamGo.GetComponent<SpriteRenderer>();
            beamSr.sprite = SpriteGenerator.CreateFlashlightBeamSprite();
            beamSr.sortingOrder = 8;
            _beamTransform = beamGo.transform;
        }

        private void Update()
        {
            if (levelManager != null && levelManager.IsFrozen)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 input = ReadSwimInput();
            Vector2 targetVel = input * swimSpeed;
            _rb.linearVelocity = Vector2.Lerp(_rb.linearVelocity, targetVel, Time.deltaTime * accelSmooth);

            Vector3 p = transform.position;
            p.x = Mathf.Clamp(p.x, minBounds.x, maxBounds.x);
            p.y = Mathf.Clamp(p.y, minBounds.y, maxBounds.y);
            transform.position = p;

            if (input.x > 0.05f) _facingRight = true;
            else if (input.x < -0.05f) _facingRight = false;

            if (_sr != null) _sr.flipX = !_facingRight;

            if (_beamTransform != null)
            {
                _beamTransform.localPosition = new Vector3(_facingRight ? 1.02f : -1.02f, -0.04f, 0f);
                _beamTransform.localScale = new Vector3(_facingRight ? 1f : -1f, 1f, 1f);
            }

            float tiltAngle = input.y * (_facingRight ? 18f : -18f);
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, tiltAngle), Time.deltaTime * 8f);

            _bubbleTimer -= Time.deltaTime;
            if (_bubbleTimer <= 0f)
            {
                _bubbleTimer = 0.65f;
                Vector3 mouthPos = transform.position + new Vector3(_facingRight ? 0.45f : -0.45f, 0.12f, 0f);
                VfxSpawner.SpawnBurst(mouthPos, new Color(0.70f, 0.96f, 1f, 0.85f), 2, 1.1f, 0.11f, -0.45f);
            }

            if (_invincibleTimer > 0f)
            {
                _invincibleTimer -= Time.deltaTime;
                if (_sr != null)
                {
                    Color c = _sr.color;
                    c.a = Mathf.Sin(Time.time * 30f) > 0f ? 0.35f : 1f;
                    _sr.color = c;
                }
            }
            else if (_sr != null && _sr.color.a < 0.99f)
            {
                Color c = _sr.color;
                c.a = 1f;
                _sr.color = c;
            }
        }

        private Vector2 ReadSwimInput()
        {
            float x = 0f, y = 0f;
            if (_touchLeft) x -= 1f;
            if (_touchRight) x += 1f;
            if (_touchUp) y += 1f;
            if (_touchDown) y -= 1f;

#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;
            }
#else
            x += Input.GetAxisRaw("Horizontal");
            y += Input.GetAxisRaw("Vertical");
#endif
            Vector2 v = new Vector2(x, y);
            return v.sqrMagnitude > 1f ? v.normalized : v;
        }

        public void ApplyHazardHit(Vector3 hazardPos, float oxygenPenalty)
        {
            if (_invincibleTimer > 0f) return;
            _invincibleTimer = 1.35f;

            Vector2 push = ((Vector2)(transform.position - hazardPos)).normalized;
            _rb.linearVelocity = push * 7.5f;

            AudioManager.Instance?.PlayShock();
            VfxSpawner.SpawnBurst(transform.position, new Color(1f, 0.35f, 0.65f), 16, 4.8f, 0.16f, 0f);
            CameraFollow2D.TriggerShake(0.24f, 0.25f);
            levelManager?.ModifyOxygen(-oxygenPenalty);
        }

        public void SetTouchDirection(int dir, bool held)
        {
            switch (dir)
            {
                case 0: _touchLeft = held; break;
                case 1: _touchRight = held; break;
                case 2: _touchUp = held; break;
                case 3: _touchDown = held; break;
            }
        }
    }
}
