using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeIceSource : MonoBehaviour, IPrototypeInteractable
    {
        [SerializeField] private bool refillOnly;
        [SerializeField] private Light sourceLight;
        [SerializeField] private Material depletedCoreMaterial;
        [SerializeField] private PrototypeIceCoreEncounter encounter;
        [SerializeField, Min(0.1f)] private float refillSeconds = 5f;

        private float readyAt;
        private float readyIntensity;

        public string Prompt => refillOnly ? "[E] Draw Ice from the frost vent (+1)" : "[E] Absorb the Ice core";

        private void Awake()
        {
            if (sourceLight != null) readyIntensity = sourceLight.intensity;
        }

        private void Update()
        {
            if (refillOnly && sourceLight != null)
                sourceLight.intensity = Time.time >= readyAt ? readyIntensity : readyIntensity * 0.2f;
        }

        public string GetPrompt(PrototypePlayerProgression progression)
        {
            if (progression == null) return string.Empty;
            if (!refillOnly) return progression.IceUnlocked ? string.Empty : Prompt;
            if (!progression.IceUnlocked) return string.Empty;
            if (progression.IceCharges >= progression.MaximumIceCharges) return "Frost vent | Charges full";
            return Time.time >= readyAt ? Prompt : $"Frost vent | Recovering ({Mathf.CeilToInt(readyAt - Time.time)}s)";
        }

        public bool CanInteract(PrototypePlayerProgression progression)
        {
            if (progression == null) return false;
            return refillOnly
                ? progression.IceUnlocked && progression.IceCharges < progression.MaximumIceCharges && Time.time >= readyAt
                : !progression.IceUnlocked;
        }

        public void Interact(PrototypePlayerProgression progression)
        {
            if (!CanInteract(progression)) return;
            if (refillOnly)
            {
                if (progression.AddIceCharge()) readyAt = Time.time + refillSeconds;
                return;
            }

            progression.UnlockIce();
            if (progression.TryGetComponent(out PrototypeFireCombat combat))
            {
                combat.EquipIce();
                combat.Notify("Ice restored");
            }

            if (progression.TryGetComponent(out PrototypeIceFreeze freeze) && sourceLight != null)
                freeze.ShowAbsorption(sourceLight.transform.position);
            if (sourceLight != null) sourceLight.intensity = readyIntensity * 0.2f;
            if (depletedCoreMaterial != null)
                foreach (Renderer crystal in GetComponentsInChildren<Renderer>())
                    crystal.sharedMaterial = depletedCoreMaterial;
            encounter?.Begin();
        }
    }
}
