using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PrototypeBasinRecovery : MonoBehaviour
    {
        [SerializeField] private PrototypePlayerController player;
        [SerializeField] private Transform returnPoint;
        private BoxCollider basin;

        private void Awake() => basin = GetComponent<BoxCollider>();

        private void LateUpdate()
        {
            if (player == null || player.InputLocked || returnPoint == null ||
                !basin.bounds.Contains(player.transform.position)) return;

            player.ReturnToGround(returnPoint.position);
        }
    }
}
