using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeIceBreach : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Transform retreatShutter;
        [SerializeField] private BoxCollider cryogenicsShutter;
        [SerializeField] private GameObject responseBots;
        [SerializeField] private Light lockdownLight;
        [SerializeField] private Transform burstDirection;
        private Vector3 shutterClosedPosition;
        private Quaternion shutterClosedRotation;
        private float breachStartedAt;

        public bool IsLockedDown { get; private set; }
        public bool IsBreached { get; private set; }
        public bool IsInBurstRange => IsLockedDown && !IsBreached && player != null && cryogenicsShutter != null &&
            (cryogenicsShutter.ClosestPoint(player.position + Vector3.up) - (player.position + Vector3.up)).sqrMagnitude <= 2.7f * 2.7f;

        public Vector3 DirectionToShutter => burstDirection != null ? burstDirection.forward : transform.forward;

        public Vector3 AimAtShutter(Vector3 origin)
        {
            Vector3 direction = cryogenicsShutter.transform.position - origin;
            direction.y = 0f;
            return direction.sqrMagnitude > .001f ? direction.normalized : DirectionToShutter;
        }

        public void BeginLockdown()
        {
            if (IsLockedDown) return;
            IsLockedDown = true;
            if (player != null && player.TryGetComponent(out PrototypeFireCombat combat))
                combat.EquipFire();
            if (lockdownLight != null) lockdownLight.enabled = true;
            if (responseBots != null) responseBots.SetActive(true);
        }

        public bool TryBreach()
        {
            if (!IsInBurstRange) return false;
            IsBreached = true;
            breachStartedAt = Time.time;
            shutterClosedPosition = cryogenicsShutter.transform.position;
            shutterClosedRotation = cryogenicsShutter.transform.rotation;
            cryogenicsShutter.enabled = false;
            if (lockdownLight != null) lockdownLight.enabled = false;
            return true;
        }

        private void Update()
        {
            if (!IsLockedDown) return;
            if (retreatShutter != null)
            {
                Vector3 position = retreatShutter.localPosition;
                position.y = Mathf.MoveTowards(position.y, 1.72f, 7.5f * Time.deltaTime);
                retreatShutter.localPosition = position;
            }
            if (!IsBreached || !cryogenicsShutter.gameObject.activeSelf) return;
            float progress = Mathf.Clamp01((Time.time - breachStartedAt) / .62f);
            float ease = 1f - (1f - progress) * (1f - progress);
            var panel = cryogenicsShutter.transform;
            panel.SetPositionAndRotation(shutterClosedPosition + DirectionToShutter * (2.2f * ease) + Vector3.up * (.25f * Mathf.Sin(progress * Mathf.PI)),
                Quaternion.AngleAxis(82f * ease, Vector3.Cross(Vector3.up, DirectionToShutter)) * shutterClosedRotation);
            if (progress >= 1f) panel.gameObject.SetActive(false);
        }
    }
}
