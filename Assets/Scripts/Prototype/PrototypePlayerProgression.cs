using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    // Owns the player's elemental unlocks, charges, credentials, and evidence flags.
    public sealed class PrototypePlayerProgression : MonoBehaviour
    {
        [SerializeField] private int maximumFireCharges = 3;
        [SerializeField] private bool fireUnlockedOnDirectEntry;

        public bool FireUnlocked { get; private set; }
        public int FireCharges { get; private set; }
        public int MaximumFireCharges => maximumFireCharges;
        public bool WaterUnlocked { get; private set; }
        public int WaterCharges { get; private set; }
        public int MaximumWaterCharges => 3;
        public bool IceUnlocked { get; private set; }
        public int IceCharges { get; private set; }
        public int MaximumIceCharges => 3;
        public bool HasExperimentRecords { get; private set; }
        public bool HasIceBadge { get; private set; }

        internal void RestoreWater(bool unlocked, int charges)
        {
            WaterUnlocked = unlocked;
            WaterCharges = unlocked ? Mathf.Clamp(charges, 0, MaximumWaterCharges) : 0;
        }

        public void UnlockWater() => RestoreWater(true, Mathf.Max(WaterCharges, 1));

        public bool AddWaterCharge()
        {
            if (!WaterUnlocked || WaterCharges >= MaximumWaterCharges) return false;
            WaterCharges++;
            return true;
        }

        public bool SpendWaterCharge()
        {
            if (!WaterUnlocked || WaterCharges <= 0) return false;
            WaterCharges--;
            return true;
        }

        internal void RestoreIce(bool unlocked, int charges)
        {
            IceUnlocked = unlocked;
            IceCharges = unlocked ? Mathf.Clamp(charges, 0, MaximumIceCharges) : 0;
        }

        internal void UnlockIce() => RestoreIce(true, Mathf.Max(IceCharges, 1));

        internal bool AddIceCharge()
        {
            if (!IceUnlocked || IceCharges >= MaximumIceCharges) return false;
            IceCharges++;
            return true;
        }

        internal bool SpendIceCharge()
        {
            if (!IceUnlocked || IceCharges <= 0) return false;
            IceCharges--;
            return true;
        }

        internal void CollectExperimentRecords() => HasExperimentRecords = true;
        internal void CollectIceBadge() => HasIceBadge = true;

        private void Start()
        {
            if (PrototypeSectorArrival.TryRestore(this)) return;

            // Opening a later scene directly in the Editor starts with an empty fire meter.
            FireUnlocked = fireUnlockedOnDirectEntry;
        }

        internal void RestoreFire(bool unlocked, int charges)
        {
            FireUnlocked = unlocked;
            FireCharges = unlocked ? Mathf.Clamp(charges, 0, maximumFireCharges) : 0;
        }

        public bool SpendFireCharge()
        {
            if (!FireUnlocked || FireCharges <= 0) return false;
            FireCharges--;
            return true;
        }

        public void UnlockFire()
        {
            FireUnlocked = true;
            FireCharges = Mathf.Max(FireCharges, 1);
        }

        public bool AddFireCharge()
        {
            if (!FireUnlocked || FireCharges >= maximumFireCharges)
            {
                return false;
            }

            FireCharges++;
            return true;
        }
    }

    // Keeps the destination's entry state available for its scene-local restart.
    internal static class PrototypeSectorArrival
    {
        private static string destination;
        private static bool fireUnlocked, waterUnlocked, iceUnlocked, hasBaton, hasExperimentRecords, hasIceBadge;
        private static int fireCharges, waterCharges, iceCharges, health;
        private static PrototypeAttackMode attackMode;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => destination = null;

        internal static void Capture(string scenePath, PrototypePlayerProgression progression)
        {
            // Capture the outgoing player's state for the destination and any restart of that sector.
            destination = scenePath;
            fireUnlocked = progression.FireUnlocked;
            fireCharges = progression.FireCharges;
            waterUnlocked = progression.WaterUnlocked;
            waterCharges = progression.WaterCharges;
            iceUnlocked = progression.IceUnlocked;
            iceCharges = progression.IceCharges;
            hasExperimentRecords = progression.HasExperimentRecords;
            hasIceBadge = progression.HasIceBadge;
            attackMode = progression.GetComponent<PrototypeFireCombat>().AttackMode;
            hasBaton = progression.GetComponent<PrototypeMeleeWeapon>().IsEquipped;
            health = progression.GetComponent<PrototypePlayerHealth>().CurrentHealth;
        }

        internal static bool TryRestore(PrototypePlayerProgression progression)
        {
            if (destination != progression.gameObject.scene.path)
            {
                // Discard stale state when this scene is not the recorded destination.
                Reset();
                return false;
            }

            progression.RestoreFire(fireUnlocked, fireCharges);
            progression.RestoreWater(waterUnlocked, waterCharges);
            progression.RestoreIce(iceUnlocked, iceCharges);
            if (hasExperimentRecords) progression.CollectExperimentRecords();
            if (hasIceBadge) progression.CollectIceBadge();
            // Equipment restoration checks the unlock flags, so restore the flags before restoring the mode.
            progression.GetComponent<PrototypeFireCombat>().RestoreMode(attackMode);
            progression.GetComponent<PrototypeMeleeWeapon>().SetEquipped(hasBaton);
            progression.GetComponent<PrototypePlayerHealth>().RestoreHealth(health);
            return true;
        }
    }
}
