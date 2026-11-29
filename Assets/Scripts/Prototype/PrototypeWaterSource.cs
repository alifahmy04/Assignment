using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    // The guarded vortex restores Water. The separate deck source restores ammunition.
    public sealed class PrototypeWaterSource : MonoBehaviour, IPrototypeInteractable
    {
        [SerializeField] private bool refillOnly;
        [SerializeField] private PrototypeWaterCoreBarrier barrier;
        [SerializeField] private GameObject coreVortex;
        [SerializeField] private Light sourceLight;
        [SerializeField] private ParticleSystem leakSpray;
        [SerializeField] private PrototypeWaterCutaway cutaway;
        [SerializeField, Min(0.1f)] private float refillSeconds = 4f;

        private float readyAt;
        private float initialIntensity;

        public string Prompt => refillOnly ? "[E] Draw Water from the leak (+1 charge)" : "[E] Restore Water";

        private void Awake()
        {
            if (sourceLight != null) initialIntensity = sourceLight.intensity;
        }

        private void Update()
        {
            if (!refillOnly) return;

            bool ready = Time.time >= readyAt;
            if (sourceLight != null)
                sourceLight.intensity = ready ? initialIntensity : initialIntensity * 0.2f;
            if (leakSpray == null) return;

            if (ready && !leakSpray.isEmitting)
                leakSpray.Play();
            else if (!ready && leakSpray.isEmitting)
                leakSpray.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        public string GetPrompt(PrototypePlayerProgression progression)
        {
            if (progression == null) return string.Empty;
            if (!refillOnly)
            {
                if (progression.WaterUnlocked) return string.Empty;
                return barrier != null && barrier.IsReleased ? Prompt : "Water core | Defeat both guards to release containment";
            }

            if (!progression.WaterUnlocked) return "Leaking pipe | Restore Water at the core first";
            if (progression.WaterCharges >= progression.MaximumWaterCharges) return "Leaking pipe | Charges full";
            return Time.time >= readyAt ? Prompt : $"Leaking pipe | Pressure recovering ({Mathf.CeilToInt(readyAt - Time.time)}s)";
        }

        public bool CanInteract(PrototypePlayerProgression progression)
        {
            if (progression == null) return false;
            return refillOnly
                ? progression.WaterUnlocked && Time.time >= readyAt && progression.WaterCharges < progression.MaximumWaterCharges
                : !progression.WaterUnlocked && barrier != null && barrier.IsReleased;
        }

        public void Interact(PrototypePlayerProgression progression)
        {
            if (!CanInteract(progression)) return;
            if (refillOnly)
            {
                if (progression.AddWaterCharge()) readyAt = Time.time + refillSeconds;
                return;
            }

            progression.UnlockWater();
            progression.GetComponent<PrototypeFireCombat>()?.EquipWater();
            if (coreVortex != null) coreVortex.SetActive(false);
            if (sourceLight != null) sourceLight.intensity = initialIntensity * 0.25f;
            cutaway?.TryPlay(progression.GetComponent<PrototypePlayerController>());
        }
    }
}
