using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    // The workstation supplies evidence and tracks the Water level's objectives.
    public sealed class PrototypeWaterRecords : MonoBehaviour, IPrototypeInteractable
    {
        [SerializeField] private PrototypeFireSuppressionSystem transferShutter;
        [SerializeField] private PrototypeFireSuppressionSystem innerShutter;
        [SerializeField] private PrototypeWaterCoreBarrier coreBarrier;
        [SerializeField] private PrototypeWaterPlatform platform;
        [SerializeField, TextArea(4, 9)] private string report;

        public string Report => report;
        public string Prompt => "[E] Copy Containment Log C-01";

        public string GetPrompt(PrototypePlayerProgression progression)
        {
            if (progression == null) return string.Empty;
            if (progression.HasExperimentRecords) return "[Tab] Read Containment Log C-01";
            return Prompt;
        }

        public bool CanInteract(PrototypePlayerProgression progression) => progression != null &&
            !progression.HasExperimentRecords;

        public void Interact(PrototypePlayerProgression progression)
        {
            if (!CanInteract(progression)) return;
            // Store evidence on the player so the lift, inventory, and next scene share the same flag.
            progression.CollectExperimentRecords();
        }

        public string GetObjective(PrototypePlayerProgression progression)
        {
            // Once either office item is collected, point to the missing item regardless of pickup order.
            if (progression.HasIceBadge)
                return progression.HasExperimentRecords ? "Records secured. Take the Ice Wing lift."
                    : "Copy Containment Log C-01 from the office workstation.";
            if (progression.HasExperimentRecords) return "Find the Ice Wing maintenance badge in the office.";
            // Use the latched milestone so the objective does not regress if the bridge coasts past center.
            if (platform != null && platform.HasReachedCenter)
                return "Cross the reservoir. Collect the maintenance badge and Containment Log C-01.";
            if (transferShutter != null && !transferShutter.RouteOpen) return "Use Fire on the transfer shutter's heat sensor.";
            if (innerShutter != null && !innerShutter.RouteOpen) return "Find the second heat sensor and open the inner lab.";
            if (coreBarrier != null && !coreBarrier.IsReleased) return "Defeat both guards to release the Water core.";
            if (!progression.WaterUnlocked) return "Absorb the Water core.";
            return "Use Water Cannon from either ledge. Release it when the bridge lines up with the openings.";
        }
    }
}
