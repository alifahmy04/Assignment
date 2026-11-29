using UnityEngine;
using UnityEngine.InputSystem;

namespace ElementalAnomaly.Prototype
{
    [RequireComponent(typeof(PrototypePlayerController), typeof(PrototypePlayerProgression), typeof(PrototypeFireCombat))]
    public sealed class PrototypeIceFreeze : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float range = 12f;
        [SerializeField, Min(0.1f)] private float freezeSeconds = 4f;
        [SerializeField, Min(0.1f)] private float castCooldown = 0.65f;
        [SerializeField] private LineRenderer frostBeam;
        [SerializeField] private ParticleSystem iceBurst;
        [SerializeField] private GameObject frozenShell;
        [SerializeField] private AudioSource castAudio;

        private const float BeamSeconds = 0.2f;
        private PrototypePlayerController player;
        private PrototypePlayerProgression progression;
        private PrototypeFireCombat combat;
        private float nextCastAt;
        private float beamUntil;

        private void Awake()
        {
            player = GetComponent<PrototypePlayerController>();
            progression = GetComponent<PrototypePlayerProgression>();
            combat = GetComponent<PrototypeFireCombat>();
        }

        private void Update()
        {
            if (frostBeam != null && frostBeam.enabled)
            {
                float remaining = Mathf.Clamp01((beamUntil - Time.time) / BeamSeconds);
                frostBeam.widthMultiplier = 0.09f * remaining;
                if (remaining <= 0f) frostBeam.enabled = false;
            }

            if (!combat.IceMode || player.InputLocked || Time.time < nextCastAt ||
                Mouse.current?.leftButton.wasPressedThisFrame != true) return;
            if (!progression.SpendIceCharge())
            {
                combat.Notify("Refill at the frost vent.");
                return;
            }

            nextCastAt = Time.time + castCooldown;
            Vector3 origin = combat.AttackOrigin;
            Vector3 direction = combat.GetAimPoint(40f) - origin;
            if (direction.sqrMagnitude < 0.001f) direction = transform.forward;
            var ray = new Ray(origin, direction.normalized);

            // Use the cast origin for the final hit, so the reticle cannot shoot around cover.
            bool hitSurface = combat.TryGetFirstHit(ray, range, out var hit);
            Vector3 end = hitSurface ? hit.point : ray.GetPoint(range);
            ShowBeam(origin, end);
            if (castAudio != null && castAudio.clip != null) castAudio.PlayOneShot(castAudio.clip);
            if (!hitSurface) return;
            EmitIce(end + hit.normal * 0.02f, hit.normal, 25);
            var enemy = hit.collider.GetComponentInParent<PrototypeDummyEnemy>();
            if (enemy == null || enemy.IsDefeated) return;
            enemy.Freeze(freezeSeconds, frozenShell);
            combat.Notify("Target frozen");
        }

        internal void ShowAbsorption(Vector3 source)
        {
            Vector3 destination = combat.AttackOrigin;
            ShowBeam(source, destination);
            EmitIce(destination, Vector3.up, 40);
            if (castAudio != null && castAudio.clip != null) castAudio.PlayOneShot(castAudio.clip, 0.7f);
        }

        private void ShowBeam(Vector3 start, Vector3 end)
        {
            if (frostBeam == null) return;
            beamUntil = Time.time + BeamSeconds;
            frostBeam.SetPosition(0, start);
            frostBeam.SetPosition(1, end);
            frostBeam.widthMultiplier = 0.09f;
            frostBeam.enabled = true;
        }

        private void EmitIce(Vector3 position, Vector3 direction, int count)
        {
            if (iceBurst == null) return;
            iceBurst.transform.SetPositionAndRotation(position, Quaternion.FromToRotation(Vector3.forward, direction));
            if (!iceBurst.isPlaying) iceBurst.Play();
            iceBurst.Emit(count);
        }

        private void OnDisable()
        {
            if (frostBeam != null) frostBeam.enabled = false;
            if (iceBurst != null) iceBurst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
