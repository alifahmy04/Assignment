using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ElementalAnomaly.Prototype
{
    [RequireComponent(typeof(PrototypePlayerController), typeof(PrototypePlayerProgression), typeof(PrototypeFireCombat))]
    public sealed class PrototypeFireBurst : MonoBehaviour
    {
        [SerializeField] private PrototypeIceBreach breach;
        [SerializeField] private PrototypeIceControlRoom controlRoom;
        [SerializeField] private ParticleSystem blast;
        [SerializeField] private Light handGlow;
        [SerializeField] private AudioSource impactAudio;
        private readonly HashSet<PrototypeDummyEnemy> enemies = new HashSet<PrototypeDummyEnemy>();
        private PrototypePlayerController player;
        private PrototypePlayerProgression progression;
        private PrototypeFireCombat combat;
        private float nextBurst;
        private float flashUntil;
        public bool Unlocked { get; private set; }

        private void Awake()
        {
            player = GetComponent<PrototypePlayerController>();
            progression = GetComponent<PrototypePlayerProgression>();
            combat = GetComponent<PrototypeFireCombat>();
        }

        private void Update()
        {
            bool desperate = breach != null && breach.IsLockedDown && !breach.IsBreached;
            bool atControlShutter = controlRoom != null && controlRoom.CanBreach(transform.position);
            if (handGlow != null)
            {
                handGlow.enabled = ((desperate || atControlShutter) && combat.FireMode) || Time.time < flashUntil;
                handGlow.intensity = Time.time < flashUntil ? 5f : 1.6f + .4f * Mathf.Sin(12f * Time.time);
            }

            if (!combat.FireMode || player.InputLocked || Keyboard.current?.xKey.wasPressedThisFrame != true ||
                Time.time < nextBurst) return;
            if (desperate)
            {
                if (!breach.TryBreach())
                {
                    combat.Notify("Get closer to the cryogenics shutter.");
                    return;
                }
                Unlocked = true;
                Fire(breach.AimAtShutter(combat.AttackOrigin), true);
                combat.Notify("Fire Burst unlocked | X");
            }
            else if (atControlShutter)
            {
                Vector3 direction = controlRoom.Breach();
                Fire(direction, true);
            }
            else if (Unlocked)
            {
                if (progression.SpendFireCharge()) Fire(transform.forward, false);
                else combat.Notify("Fire Burst needs 1 Fire charge.");
            }
        }

        private void Fire(Vector3 forward, bool firstBurst)
        {
            nextBurst = Time.time + .8f;
            flashUntil = Time.time + .16f;
            Vector3 origin = combat.AttackOrigin;
            if (blast != null)
            {
                blast.transform.SetPositionAndRotation(origin, Quaternion.LookRotation(forward));
                blast.Play();
                blast.Emit(firstBurst ? 75 : 38);
            }
            if (firstBurst && impactAudio != null) impactAudio.Play();

            enemies.Clear();
            foreach (var hit in Physics.OverlapSphere(origin, 2.8f, ~0, QueryTriggerInteraction.Ignore))
            {
                var enemy = hit.GetComponentInParent<PrototypeDummyEnemy>();
                if (enemy == null || enemies.Contains(enemy)) continue;
                Vector3 offset = hit.bounds.center - origin;
                if (!firstBurst && Vector3.Dot(forward, offset.normalized) < .3f) continue;
                if (Physics.Linecast(origin, hit.bounds.center, out var obstruction, ~0, QueryTriggerInteraction.Ignore) &&
                    !obstruction.transform.IsChildOf(enemy.transform)) continue;
                enemies.Add(enemy);
                enemy.Stagger(firstBurst ? 2.5f : 1.5f);
                if (!firstBurst) enemy.TakeDamage(1);
            }
        }
    }
}
