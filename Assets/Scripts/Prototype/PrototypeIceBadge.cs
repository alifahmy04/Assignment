using UnityEngine;

namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeIceBadge : MonoBehaviour, IPrototypeInteractable
    {
        [SerializeField] private GameObject badge;
        [SerializeField] private Light liftIndicator;

        public string Prompt => "[E] Take Ice Wing maintenance badge";
        public string GetPrompt(PrototypePlayerProgression progression) => CanInteract(progression) ? Prompt : string.Empty;
        public bool CanInteract(PrototypePlayerProgression progression) => progression != null && !progression.HasIceBadge;

        public void Interact(PrototypePlayerProgression progression)
        {
            if (!CanInteract(progression)) return;
            progression.CollectIceBadge();
            if (badge != null) badge.SetActive(false);
            if (liftIndicator != null)
            {
                liftIndicator.color = new Color(0.2f, 1f, 0.42f);
                liftIndicator.intensity *= 1.5f;
            }
        }
    }
}
