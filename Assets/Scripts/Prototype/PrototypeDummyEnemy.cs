using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeDummyEnemy : MonoBehaviour
    {
        private const float PushClearance = 0.025f;

        [SerializeField, Min(1)] private int hitPoints = 3;
        [SerializeField, Min(1)] private int contactDamage = 1;
        [SerializeField, Min(0.1f)] private float contactDamageCooldown = 1f;
        [SerializeField, ColorUsage(true, true)] private Color hostileGlowColor = new Color(1f, 0.01f, 0.01f);
        [SerializeField, Range(0f, 3f)] private float hostileGlowIntensity = 0.001f;
        private Renderer targetRenderer;
        private Renderer[] renderers;
        private Color originalColor = Color.white;
        private float nextContactDamage;
        private float staggeredUntil;
        private GameObject frostShell;
        private BoxCollider pushCollider;
        private PrototypeReservoirPursuit pursuit;
        private readonly RaycastHit[] pushObstacles = new RaycastHit[16];

        public bool IsDefeated => hitPoints <= 0;
        public bool IsStaggered => Time.time < staggeredUntil;

        public void Stagger(float duration) => staggeredUntil = Mathf.Max(staggeredUntil, Time.time + duration);

        internal float ApplyWaterPush(Vector3 direction, float requestedStep)
        {
            direction.y = 0f;
            if (IsDefeated || !isActiveAndEnabled || pushCollider == null || !pushCollider.enabled ||
                direction.sqrMagnitude < 0.001f) return 0f;
            direction.Normalize();

            Transform shape = pushCollider.transform;
            Vector3 size = Vector3.Scale(pushCollider.size, shape.lossyScale);
            Vector3 halfExtents = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z)) * 0.5f;
            halfExtents = Vector3.Max(Vector3.one * 0.001f, halfExtents - Vector3.one * PushClearance);
            int hits = Physics.BoxCastNonAlloc(shape.TransformPoint(pushCollider.center), halfExtents, direction,
                pushObstacles, shape.rotation, requestedStep + PushClearance, ~0, QueryTriggerInteraction.Ignore);
            float step = requestedStep;
            for (int i = 0; i < hits; i++)
            {
                RaycastHit obstacle = pushObstacles[i];
                if (!obstacle.transform.IsChildOf(transform))
                    step = Mathf.Min(step, Mathf.Max(0f, obstacle.distance - PushClearance));
            }

            Vector3 next = transform.position + direction * step;
            if (step <= 0f || (pursuit != null && !pursuit.AllowsPosition(next)) ||
                !Physics.Raycast(next + Vector3.up * 0.2f, Vector3.down, 0.5f, ~0, QueryTriggerInteraction.Ignore))
                return 0f;

            transform.position = next;
            // Keep pursuit from counteracting this physics step. A longer stagger still takes precedence.
            Stagger(Time.fixedDeltaTime * 2f);
            return step;
        }

        internal void Freeze(float duration, GameObject frostVisual)
        {
            Stagger(duration);
            if (frostShell == null && frostVisual != null)
            {
                frostShell = Instantiate(frostVisual, transform, false);
                frostShell.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                frostShell.SetActive(true);
            }
            CancelInvoke(nameof(ClearFrost));
            Invoke(nameof(ClearFrost), duration);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(ClearFrost));
            ClearFrost();
        }

        private void ClearFrost()
        {
            if (frostShell == null) return;
            frostShell.SetActive(false);
            Destroy(frostShell);
            frostShell = null;
        }

        private void Awake()
        {
            pushCollider = GetComponent<BoxCollider>();
            pursuit = GetComponent<PrototypeReservoirPursuit>();
            targetRenderer = GetComponentInChildren<Renderer>();
            renderers = GetComponentsInChildren<Renderer>();
            if (targetRenderer != null && targetRenderer.sharedMaterial != null)
            {
                originalColor = targetRenderer.sharedMaterial.color;
            }

            foreach (Renderer renderer in renderers)
            {
                Material material = renderer.material;
                if (!material.HasProperty("_EmissionColor")) continue;
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", hostileGlowColor * hostileGlowIntensity);
            }
        }

        public void TakeDamage(int amount)
        {
            hitPoints -= amount;
            if (targetRenderer != null)
            {
                targetRenderer.material.color = Color.red;
                CancelInvoke(nameof(ResetColor));
                Invoke(nameof(ResetColor), 0.15f);
            }

            if (hitPoints <= 0)
            {
                gameObject.SetActive(false);
            }
        }

        public void TryDamagePlayer(PrototypePlayerHealth playerHealth)
        {
            if (playerHealth == null || IsStaggered || Time.time < nextContactDamage) return;
            nextContactDamage = Time.time + contactDamageCooldown;
            playerHealth.TakeDamage(contactDamage);
        }

        private void ResetColor()
        {
            if (targetRenderer != null)
            {
                targetRenderer.material.color = originalColor;
            }
        }
    }
}
