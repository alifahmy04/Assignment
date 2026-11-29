using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    // Uses the sector transition to retain the player's entry state.
    public sealed class PrototypeIceLift : MonoBehaviour, IPrototypeInteractable
    {
        [SerializeField] private string destination;

        public string Prompt => "[E] Take the lift to the Ice Wing";

        public string GetPrompt(PrototypePlayerProgression progression)
        {
            if (progression == null) return string.Empty;
            if (!progression.HasIceBadge) return "Ice lift locked | Ice Wing maintenance badge required";
            return progression.HasExperimentRecords ? Prompt
                : "Ice lift ready | Copy Containment Log C-01 before leaving";
        }

        public bool CanInteract(PrototypePlayerProgression progression)
            => progression != null && progression.HasIceBadge && progression.HasExperimentRecords &&
               Application.CanStreamedLevelBeLoaded(destination) &&
               progression.TryGetComponent(out PrototypePlayerFailure flow) &&
               !flow.HasFailed && !flow.HasCompleted;

        public void Interact(PrototypePlayerProgression progression)
        {
            if (CanInteract(progression))
                progression.GetComponent<PrototypePlayerFailure>().CompleteStage(destination);
        }
    }
}
