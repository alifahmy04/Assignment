using System;
using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeIceCoreEncounter : MonoBehaviour
    {
        [Serializable]
        private sealed class Reserve
        {
            public PrototypeDummyEnemy quadShell;
            public Transform shutter;
            public Light deploymentLight;
            [NonSerialized] public Vector3 closedPosition;
        }

        [SerializeField] private PrototypeIceArrival director;
        [SerializeField] private Reserve[] reserves;
        [SerializeField, Min(0.1f)] private float warningSeconds = 3.5f;
        [SerializeField, Min(0.1f)] private float releaseInterval = 1.35f;
        [SerializeField, Min(0.1f)] private float shutterSeconds = 0.65f;
        [SerializeField, Min(0.1f)] private float shutterTravel = 1.85f;

        private float startedAt;
        private int releasedCount;
        private int defeatedCount;

        public bool HasStarted { get; private set; }
        public bool IsCleared => HasStarted && defeatedCount == reserves.Length;

        private void Awake()
        {
            foreach (Reserve reserve in reserves)
                reserve.closedPosition = reserve.shutter.localPosition;
        }

        internal void Begin()
        {
            if (HasStarted) return;
            HasStarted = true;
            startedAt = Time.time;
            director.ShowRadioLine("Cryogenics reserve units, engage. Keep C-01 out of the control room.", warningSeconds);
            foreach (Reserve reserve in reserves)
                reserve.deploymentLight.enabled = true;
        }

        private void Update()
        {
            if (!HasStarted || IsCleared) return;

            float elapsed = Time.time - startedAt;
            for (int index = releasedCount; index < reserves.Length; index++)
            {
                float openingTime = elapsed - warningSeconds - index * releaseInterval;
                if (openingTime < 0f) break;

                Reserve reserve = reserves[index];
                float progress = Mathf.SmoothStep(0f, 1f, openingTime / shutterSeconds);
                reserve.shutter.localPosition = reserve.closedPosition + Vector3.up * (shutterTravel * progress);
                if (openingTime < shutterSeconds) break;

                reserve.quadShell.gameObject.SetActive(true);
                releasedCount++;
            }

            defeatedCount = 0;
            foreach (Reserve reserve in reserves)
            {
                if (!reserve.quadShell.IsDefeated) continue;
                defeatedCount++;
                reserve.deploymentLight.enabled = false;
            }
        }

        internal string GetObjective()
        {
            if (IsCleared) return "Cryogenics security defeated.";
            if (releasedCount == 0) return "Reserve units deploying | [4] Ice, LMB Freeze";
            return $"Defeat the reserve QuadShells ({defeatedCount}/{reserves.Length})";
        }
    }
}
