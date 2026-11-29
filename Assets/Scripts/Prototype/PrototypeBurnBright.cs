using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    // Passive equipment visuals; the existing component identity preserves scene references.
    [RequireComponent(typeof(PrototypePlayerProgression), typeof(PrototypeFireCombat))]
    public sealed class PrototypeBurnBright : MonoBehaviour
    {
        public Light flameLight;
        public ParticleSystem[] handFlames;
        [Min(0f)] public float lightIntensity = 5f;
        [SerializeField] private ParticleSystem[] handFrost;
        [SerializeField] private ParticleSystem[] handWater;

        public bool IsActive { get; private set; }

        private PrototypePlayerProgression progression;
        private PrototypePlayerController player;
        private PrototypePlayerHealth health;
        private PrototypeFireCombat combat;
        private float startedAt;
        private bool frostActive;
        private bool waterActive;

        private void Awake()
        {
            progression = GetComponent<PrototypePlayerProgression>();
            player = GetComponent<PrototypePlayerController>();
            health = GetComponent<PrototypePlayerHealth>();
            combat = GetComponent<PrototypeFireCombat>();
            SetFire(false);
            SetParticles(handFrost, false);
            SetParticles(handWater, false);
        }

        private void LateUpdate()
        {
            bool canShowEffects = combat != null && combat.isActiveAndEnabled &&
                progression != null && (player == null || !player.InputLocked) &&
                (health == null || health.CurrentHealth > 0);
            bool showFire = canShowEffects && combat.FireMode && progression.FireUnlocked;
            bool showFrost = canShowEffects && combat.IceMode && progression.IceUnlocked;
            bool showWater = canShowEffects && combat.WaterMode && progression.WaterUnlocked;
            if (showFire != IsActive) SetFire(showFire);
            if (showFrost != frostActive)
            {
                frostActive = showFrost;
                SetParticles(handFrost, frostActive);
            }
            if (showWater != waterActive)
            {
                waterActive = showWater;
                SetParticles(handWater, waterActive);
            }
            if (IsActive && flameLight != null)
            {
                float fade = Mathf.Clamp01((Time.time - startedAt) / .2f);
                float flicker = .94f + .12f * Mathf.PerlinNoise(Time.time * 6f, 9f);
                flameLight.intensity = lightIntensity * fade * flicker;
            }
        }

        private void SetFire(bool active)
        {
            IsActive = active;
            if (active) startedAt = Time.time;
            if (flameLight != null)
            {
                flameLight.intensity = 0f;
                flameLight.enabled = active;
            }
            SetParticles(handFlames, active);
        }

        private static void SetParticles(ParticleSystem[] systems, bool active)
        {
            if (systems == null) return;
            foreach (var particles in systems)
            {
                if (particles == null) continue;
                if (active) particles.Play(true);
                else particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

        private void OnDisable()
        {
            SetFire(false);
            frostActive = false;
            SetParticles(handFrost, false);
            waterActive = false;
            SetParticles(handWater, false);
        }
    }
}
