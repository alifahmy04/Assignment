using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ElementalAnomaly.Prototype
{
    // Runs the intercom conversation and shares its caption panel with radio and finale dialogue.
    public sealed class PrototypeIceArrival : MonoBehaviour, IPrototypeInteractable
    {
        [SerializeField] private PrototypeIceBreach breach;
        [SerializeField] private TMP_Text directorCaption;
        [SerializeField] private Texture sheoPortrait;
        [SerializeField] private Texture revealedDirectorPortrait;
        private bool heardDirector;
        private const string Challenge = "You kept me locked up. Why should I trust you?";
        private const string Claim = "I'm just taking back what was mine to begin with.";
        private float lineEndsAt;
        private float radioEndsAt;
        private int currentLine = -1;
        private RawImage portraitImage;
        private Texture directorPortrait;
        private PrototypePlayerController listener;
        private bool previousInputLock;
        private bool claimedPowers;

        public bool IsSpeaking => currentLine >= 0;

        private void Awake()
        {
            if (directorCaption == null) return;
            portraitImage = directorCaption.transform.parent.GetComponentInChildren<RawImage>(true);
            if (portraitImage != null) directorPortrait = portraitImage.texture;
        }

        public string Prompt => "[E] Use cryogenics intercom";
        public string GetPrompt(PrototypePlayerProgression progression)
            => heardDirector ? "Cryogenics door | Sealed by order of the Director" : Prompt;
        public bool CanInteract(PrototypePlayerProgression progression) => progression != null && !heardDirector;

        public void Interact(PrototypePlayerProgression progression)
        {
            if (!CanInteract(progression)) return;
            heardDirector = true;
            if (directorCaption == null) return;
            listener = progression.GetComponent<PrototypePlayerController>();
            if (listener != null)
            {
                previousInputLock = listener.InputLocked;
                listener.SetInputLocked(true);
            }
            ShowLine(0, "<b>DIRECTOR</b>\nYou've already taken so much from us. We can't afford to lose more. Step away from the core, and I'll call off security.", true, 8.5f);
            directorCaption.transform.parent.gameObject.SetActive(true);
        }

        private void Update()
        {
            if (!IsSpeaking)
            {
                if (radioEndsAt > 0f && Time.unscaledTime >= radioEndsAt) HideRadioLine();
                return;
            }
            // Timed lines advance on their own. The choice line has no delay and waits for 1 or 2.
            if (Time.unscaledTime < lineEndsAt) return;
            switch (currentLine)
            {
                case 0:
                    ShowLine(1, $"<b>C-01 · CHOOSE A REPLY</b>\n[1] {Challenge}\n[2] {Claim}", false, 0f);
                    break;
                case 1:
                    var keyboard = Keyboard.current;
                    if (keyboard == null) return;
                    bool first = keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame;
                    bool second = keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame;
                    if (!first && !second) return;
                    claimedPowers = !first && second;
                    ShowLine(2, "<b>C-01</b>\n" + (claimedPowers ? Claim : Challenge), false, 4.5f);
                    break;
                case 2:
                    string reply = claimedPowers
                        ? "Yours, huh? We'll see about that. Security, contain C-01."
                        : "I was hoping to reach a compromise, but your tone says it all. Goodbye now.";
                    ShowLine(3, "<b>DIRECTOR</b>\n" + reply, true, claimedPowers ? 4.5f : 4.5f);
                    break;
                case 3:
                    // Both replies lead to lockdown after the Director's response finishes.
                    EndDialogue();
                    if (breach != null) breach.BeginLockdown();
                    break;
            }
        }

        private void ShowLine(int index, string text, bool directorSpeaking, float duration)
        {
            currentLine = index;
            lineEndsAt = Time.unscaledTime + duration;
            directorCaption.text = text;
            SetPortrait(directorSpeaking ? directorPortrait : sheoPortrait);
        }

        internal void ShowRadioLine(string text, float duration)
            => ShowDialogueLine(text, duration, "DIRECTOR", directorPortrait);

        // The control room advances these lines explicitly and can show the revealed Director.
        internal void ShowConfrontationLine(string text, string speaker)
            => ShowDialogueLine(text, float.PositiveInfinity, speaker,
                speaker == "DIRECTOR" ? revealedDirectorPortrait : sheoPortrait);

        private void ShowDialogueLine(string text, float duration, string speaker, Texture portrait)
        {
            // An intercom choice owns the panel until its conversation ends.
            if (IsSpeaking || directorCaption == null) return;
            radioEndsAt = Time.unscaledTime + duration;
            directorCaption.text = "<b>" + speaker + "</b>\n" + text;
            SetPortrait(portrait);
            directorCaption.transform.parent.gameObject.SetActive(true);
        }

        private void SetPortrait(Texture texture)
        {
            if (portraitImage == null) return;
            portraitImage.texture = texture;
            portraitImage.enabled = texture != null;
        }

        internal void HideRadioLine()
        {
            if (radioEndsAt <= 0f) return;
            radioEndsAt = 0f;
            if (directorCaption != null) directorCaption.transform.parent.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            EndDialogue();
            HideRadioLine();
        }

        private void EndDialogue()
        {
            if (!IsSpeaking) return;
            currentLine = -1;
            if (directorCaption != null) directorCaption.transform.parent.gameObject.SetActive(false);
            if (listener != null) listener.SetInputLocked(previousInputLock);
            listener = null;
        }

        public string GetObjective(bool fireEquipped, bool iceUnlocked)
        {
            if (iceUnlocked) return "Ice restored | [4] Ice | LMB to freeze";
            if (breach != null && breach.IsBreached) return "Reach the core and absorb Ice.";
            if (breach != null && breach.IsLockedDown)
            {
                if (!fireEquipped) return "Press 2 to equip Fire for the breach.";
                return breach.IsInBurstRange ? "[X] Fire Burst | Break through the shutter"
                    : "Security is closing in. Get close to the cryogenics shutter.";
            }
            return "Approach the sealed cryogenics door and use the intercom.";
        }
    }
}
