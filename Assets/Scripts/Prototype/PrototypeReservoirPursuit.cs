using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    [RequireComponent(typeof(PrototypeDummyEnemy))]
    public sealed class PrototypeReservoirPursuit : MonoBehaviour
    {
        [SerializeField] private PrototypePlayerController player;
        [SerializeField] private PrototypePlayerFailure stage;
        [SerializeField] private float speed = 2.2f;
        [SerializeField] private BoxCollider pursuitArea;
        private readonly RaycastHit[] obstacles = new RaycastHit[16];
        private PrototypeDummyEnemy enemy;
        private PrototypePlayerHealth health;

        private void Awake()
        {
            enemy = GetComponent<PrototypeDummyEnemy>();
            if (player != null) health = player.GetComponent<PrototypePlayerHealth>();
        }

        internal bool AllowsPosition(Vector3 position) => pursuitArea != null
            ? pursuitArea.bounds.Contains(position)
            : position.x >= -11f && position.x <= 11f && position.z >= 32f && position.z <= 51.7f;

        private void FixedUpdate()
        {
            if (player == null || stage == null || stage.HasFailed || stage.HasCompleted || player.InputLocked || enemy.IsStaggered) return;
            Vector3 offset = player.transform.position - transform.position;
            if (Mathf.Abs(offset.y) > 1f) return;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (distance < .001f) return;
            Vector3 direction = offset / distance;
            float stride = Mathf.Min(speed * Time.fixedDeltaTime, distance);
            int hits = Physics.SphereCastNonAlloc(transform.position + Vector3.up * .67f, .42f, direction,
                obstacles, Mathf.Max(stride + .12f, Mathf.Min(distance, .95f)), ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits; i++)
            {
                Transform hit = obstacles[i].transform;
                if (!hit.IsChildOf(transform) && !hit.IsChildOf(player.transform)) return;
            }

            if (distance <= .95f)
            {
                enemy.TryDamagePlayer(health);
                return;
            }

            Vector3 next = transform.position + direction * stride;
            if (!AllowsPosition(next)) return;
            transform.SetPositionAndRotation(next, Quaternion.LookRotation(direction));
        }
    }
}
