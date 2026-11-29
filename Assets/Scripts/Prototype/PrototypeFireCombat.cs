using UnityEngine;
using UnityEngine.InputSystem;

namespace ElementalAnomaly.Prototype
{
    internal enum PrototypeAttackMode { Melee, Fire, Water, Ice }

    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(PrototypePlayerProgression))]
    public sealed class PrototypeFireCombat : MonoBehaviour
    {
        public PrototypeFireProjectile projectilePrefab;
        internal PrototypeAttackMode AttackMode { get; private set; }
        public bool FireMode => AttackMode == PrototypeAttackMode.Fire;
        public bool WaterMode => AttackMode == PrototypeAttackMode.Water;
        public bool IceMode => AttackMode == PrototypeAttackMode.Ice;
        public bool ElementEquipped => AttackMode != PrototypeAttackMode.Melee;
        public string Message { get; private set; }
        private PrototypePlayerProgression progression;
        private PrototypePlayerController player;
        private PrototypeWaterCannon waterCannon;
        private PrototypeIceFreeze iceFreeze;
        private float nextShot, messageUntil;
        internal void RestoreMode(PrototypeAttackMode mode)
        {
            AttackMode = mode switch
            {
                PrototypeAttackMode.Fire when progression.FireUnlocked => mode,
                PrototypeAttackMode.Water when progression.WaterUnlocked && waterCannon != null => mode,
                PrototypeAttackMode.Ice when progression.IceUnlocked && iceFreeze != null => mode,
                _ => PrototypeAttackMode.Melee
            };
        }

        internal void EquipFire() => RestoreMode(PrototypeAttackMode.Fire);
        internal void EquipWater() => RestoreMode(PrototypeAttackMode.Water);
        internal void EquipIce() => RestoreMode(PrototypeAttackMode.Ice);
        private void Awake()
        {
            progression = GetComponent<PrototypePlayerProgression>();
            player = GetComponent<PrototypePlayerController>();
            waterCannon = GetComponent<PrototypeWaterCannon>();
            iceFreeze = GetComponent<PrototypeIceFreeze>();
        }
        private void Update()
        {
            if (player != null && player.InputLocked) return;
            if (Time.time > messageUntil) Message = "";
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.digit2Key.wasPressedThisFrame)
            {
                if (progression.FireUnlocked) EquipFire();
                else Notify("Fire suppressed - absorb the reactor with E first.");
            }
            if (keyboard != null && keyboard.digit1Key.wasPressedThisFrame) AttackMode = PrototypeAttackMode.Melee;
            if (keyboard != null && keyboard.digit3Key.wasPressedThisFrame && waterCannon != null)
            {
                if (progression.WaterUnlocked) EquipWater();
                else Notify("Water suppressed - absorb the Water core with E first.");
            }
            if (keyboard != null && keyboard.digit4Key.wasPressedThisFrame && iceFreeze != null)
            {
                if (progression.IceUnlocked) EquipIce();
                else Notify("Absorb the Ice core first.");
            }
            if (!FireMode || Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame || Time.time < nextShot) return;
            if (projectilePrefab == null) return;
            if (!progression.SpendFireCharge())
            {
                Notify("No Fire charges - absorb a glowing vent with E.");
                return;
            }
            nextShot = Time.time + 0.45f;
            Vector3 origin = AttackOrigin;
            Vector3 aim = GetAimPoint(40f);
            var projectile = Instantiate(projectilePrefab, origin, Quaternion.LookRotation((aim - origin).normalized));
            projectile.Owner = transform;
        }

        internal Vector3 AttackOrigin => transform.position + Vector3.up * 1.35f;

        internal Vector3 GetAimPoint(float range)
        {
            var camera = Camera.main;
            var ray = camera != null ? camera.ViewportPointToRay(new Vector3(0.5f, 0.5f)) : new Ray(transform.position + Vector3.up, transform.forward);
            return TryGetFirstHit(ray, range, out var hit) ? hit.point : ray.GetPoint(range);
        }

        internal bool TryGetFirstHit(Ray ray, float range, out RaycastHit closestHit)
        {
            closestHit = default;
            float nearest = range;
            foreach (var hit in Physics.RaycastAll(ray, range, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(transform) && hit.distance < nearest)
                {
                    nearest = hit.distance;
                    closestHit = hit;
                }
            }
            return closestHit.collider != null;
        }
        internal void Notify(string text) { Message = text; messageUntil = Time.time + 2.5f; }
    }
}
