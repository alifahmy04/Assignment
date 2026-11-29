using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ElementalAnomaly.Prototype
{
    [DefaultExecutionOrder(-40)]
    [RequireComponent(typeof(PrototypeFireCombat), typeof(PrototypePlayerProgression))]
    public sealed class PrototypeWaterCannon : MonoBehaviour
    {
        internal const float MaxBurstSeconds = 1.5f;
        private const float MaxEnemyPush = 0.65f;
        private const float EnemyPushSpeed = MaxEnemyPush / MaxBurstSeconds;
        private const float Range = 15f;
        private const int BeamPoints = 9;
        [SerializeField] private LineRenderer stream;
        [SerializeField] private ParticleSystem impactSpray;
        [SerializeField, Min(1f)] private float pressureForce = 1500f;

        private readonly Dictionary<PrototypeDummyEnemy, float> enemyPushDistances = new Dictionary<PrototypeDummyEnemy, float>();
        private PrototypeFireCombat combat;
        private PrototypePlayerProgression progression;
        private PrototypePlayerController player;
        private bool firing;
        private float endsAt;
        private RaycastHit? contact;
        private Vector3 direction;

        private void Awake()
        {
            combat = GetComponent<PrototypeFireCombat>();
            progression = GetComponent<PrototypePlayerProgression>();
            player = GetComponent<PrototypePlayerController>();
        }

        private void Update()
        {
            var mouse = Mouse.current;
            if (!combat.isActiveAndEnabled || !combat.WaterMode || mouse == null ||
                (player != null && player.InputLocked))
            {
                StopBurst();
                return;
            }

            if (mouse.leftButton.wasPressedThisFrame && !firing)
            {
                if (!progression.SpendWaterCharge())
                {
                    combat.Notify("No Water charges - draw Water from the leaking pipe on the reservoir deck.");
                    return;
                }
                enemyPushDistances.Clear();
                firing = true;
                endsAt = Time.time + MaxBurstSeconds;
            }

            if (!firing) return;
            if (!mouse.leftButton.isPressed || Time.time >= endsAt)
            {
                StopBurst();
                return;
            }

            Vector3 origin = combat.AttackOrigin;
            direction = (combat.GetAimPoint(Range) - origin).normalized;
            // Resolve contact from the player so the stream stops at cover between the camera aim and the muzzle.
            contact = combat.TryGetFirstHit(new Ray(origin, direction), Range, out var hit) ? hit : null;

            DrawStream(origin, contact?.point ?? origin + direction * Range);
            UpdateSpray();
        }

        private void FixedUpdate()
        {
            if (!firing || Time.fixedTime >= endsAt || Mouse.current?.leftButton.isPressed != true ||
                (player != null && player.InputLocked)) return;
            if (!combat.TryGetFirstHit(new Ray(combat.AttackOrigin, direction), Range, out var hit)) return;
            var platform = hit.collider.GetComponentInParent<PrototypeWaterPlatform>();
            if (platform != null)
            {
                platform.ApplyWaterPressure(direction);
                return;
            }

            var enemy = hit.collider.GetComponentInParent<PrototypeDummyEnemy>();
            if (enemy != null)
            {
                enemyPushDistances.TryGetValue(enemy, out float pushed);
                float step = Mathf.Min(MaxEnemyPush - pushed, EnemyPushSpeed * Time.fixedDeltaTime);
                if (step > 0f)
                    enemyPushDistances[enemy] = pushed + enemy.ApplyWaterPush(direction, step);
            }
            else if (hit.rigidbody != null && !hit.rigidbody.isKinematic)
                hit.rigidbody.AddForceAtPosition(direction * pressureForce, hit.point, ForceMode.Force);
        }

        private void DrawStream(Vector3 from, Vector3 to)
        {
            if (stream == null) return;
            stream.enabled = true;
            stream.positionCount = BeamPoints;
            Vector3 side = Vector3.Cross(Vector3.up, direction).normalized;
            for (int i = 0; i < BeamPoints; i++)
            {
                float fraction = (float)i / (BeamPoints - 1);
                float ripple = Mathf.Sin(fraction * 15f - Time.time * 46f) * Mathf.Sin(fraction * Mathf.PI) * 0.075f;
                stream.SetPosition(i, Vector3.Lerp(from, to, fraction) + side * ripple);
            }
        }

        private void UpdateSpray()
        {
            if (impactSpray == null) return;
            if (contact.HasValue)
            {
                var hit = contact.Value;
                impactSpray.transform.SetPositionAndRotation(hit.point, Quaternion.LookRotation(hit.normal));
                if (!impactSpray.isPlaying) impactSpray.Play();
            }
            else if (impactSpray.isEmitting) impactSpray.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private void StopBurst()
        {
            firing = false;
            contact = null;
            if (stream != null) stream.enabled = false;
            if (impactSpray != null && impactSpray.isEmitting)
                impactSpray.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private void OnDisable() => StopBurst();
    }
}
