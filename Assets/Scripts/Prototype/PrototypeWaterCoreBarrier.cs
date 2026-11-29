using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    // The local security field stays locked until both assigned guards are defeated.
    public sealed class PrototypeWaterCoreBarrier : MonoBehaviour
    {
        [SerializeField] private PrototypeDummyEnemy westGuard;
        [SerializeField] private PrototypeDummyEnemy eastGuard;
        [SerializeField] private GameObject fieldPanels;
        [SerializeField] private Light statusLight;

        public bool IsReleased { get; private set; }

        private void Update()
        {
            if (IsReleased || westGuard == null || eastGuard == null || fieldPanels == null ||
                !westGuard.IsDefeated || !eastGuard.IsDefeated)
                return;

            IsReleased = true;
            fieldPanels.SetActive(false);
            if (statusLight != null) statusLight.color = new Color(0.2f, 1f, 0.42f);
        }
    }
}
