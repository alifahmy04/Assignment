using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PrototypeWaterPlatform : MonoBehaviour
    {
        [SerializeField] private Transform dockingPoint;
        [SerializeField, Min(0.1f)] private float acceleration = 9.5f;
        [SerializeField, Min(0.1f)] private float maximumSpeed = 4.2f;
        [SerializeField, Min(0.1f)] private float drag = 24f;
        [SerializeField, Min(0.05f)] private float alignmentTolerance = 0.55f;
        [SerializeField] private Light dockIndicator;

        public bool IsAligned => railLength > 0f && Mathf.Abs(distance - railLength) <= alignmentTolerance;
        internal bool HasReachedCenter { get; private set; }
        private Rigidbody body;
        private Vector3 railStart;
        private Vector3 railDirection;
        private float railLength;
        private float distance;
        private float speed;
        private float pressure;
        private Color unalignedColor;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            if (dockIndicator != null) unalignedColor = dockIndicator.color;
            railStart = body.position;
            if (dockingPoint == null) return;
            Vector3 rail = dockingPoint.position - railStart;
            railLength = rail.magnitude;
            railDirection = rail.normalized;
        }

        public void ApplyWaterPressure(Vector3 direction) => pressure = Vector3.Dot(direction, railDirection);

        private void FixedUpdate()
        {
            if (railLength <= 0f) return;
            float delta = Time.fixedDeltaTime;
            if (Mathf.Abs(pressure) >= 0.12f) speed = Mathf.Clamp(speed + pressure * acceleration * delta, -maximumSpeed, maximumSpeed);
            else speed = Mathf.MoveTowards(speed, 0f, drag * delta);
            pressure = 0f;
            if (Mathf.Approximately(speed, 0f)) return;

            // The docking marker is halfway along the rail, with a physical stop at each end.
            float travel = 2f * railLength;
            distance = Mathf.Clamp(distance + speed * delta, 0f, travel);
            // Once the bridge reaches the center, overshooting must not undo quest progress.
            HasReachedCenter |= distance >= railLength - alignmentTolerance;
            body.MovePosition(railStart + railDirection * distance);
            if (distance <= 0f || distance >= travel) speed = 0f;
            if (dockIndicator != null)
                dockIndicator.color = IsAligned ? new Color(0.18f, 1f, 0.45f) : unalignedColor;
        }
    }
}
