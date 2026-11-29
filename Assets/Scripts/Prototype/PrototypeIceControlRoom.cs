using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace ElementalAnomaly.Prototype
{
    // Gates the final confrontation on the reserve encounter and plays the chosen ending.
    public sealed class PrototypeIceControlRoom : MonoBehaviour, IPrototypeInteractable
    {
        [SerializeField] private PrototypeIceCoreEncounter reserves;
        [SerializeField] private PrototypeIceArrival directorDialogue;
        [SerializeField] private Transform accessShutter;
        [SerializeField] private Light accessLight;
        [SerializeField] private Animator director;
        [SerializeField] private CinemachineCamera revealCamera;
        [SerializeField] private PrototypeCinemachineExploration explorationInput;

        private static readonly int RetreatState = Animator.StringToHash("Base Layer.Retreat");
        private const int ChoiceLine = 5;
        private const int SheoReplyLine = ChoiceLine + 1;
        private const int DirectorReplyLine = SheoReplyLine + 1;
        private const int EndingLine = DirectorReplyLine + 1;
        private BoxCollider shutterCollider;
        private Vector3 closedPosition;
        private Quaternion closedRotation;
        private Vector3 breachDirection;
        private float breachedAt;
        private bool breached;
        private bool destroyFacility;
        private int dialogueLine;
        private int previousPriority;
        private PrototypePlayerController player;
        private PrototypePlayerFailure stage;

        public bool IsRevealing => dialogueLine > 0;
        public string Prompt => "[E] Confront the Director";

        private void Awake() => shutterCollider = accessShutter.GetComponent<BoxCollider>();

        internal bool CanBreach(Vector3 playerPosition)
        {
            if (breached || !reserves.IsCleared) return false;
            // Test reach to the shutter's surface so Fire Burst works from either side of its width.
            Vector3 origin = playerPosition + Vector3.up;
            return (shutterCollider.ClosestPoint(origin) - origin).sqrMagnitude <= 2.7f * 2.7f;
        }

        internal Vector3 Breach()
        {
            breached = true;
            breachedAt = Time.time;
            closedPosition = accessShutter.position;
            closedRotation = accessShutter.rotation;
            breachDirection = accessShutter.forward;
            // Open the route as soon as the breach succeeds. The door keeps moving as a visual effect.
            shutterCollider.enabled = false;
            accessLight.color = new Color(.18f, 1f, .53f);
            return breachDirection;
        }

        public string GetPrompt(PrototypePlayerProgression progression)
            => CanInteract(progression) ? Prompt : string.Empty;

        public bool CanInteract(PrototypePlayerProgression progression)
            => progression != null && breached && !IsRevealing &&
               progression.TryGetComponent(out PrototypePlayerController controller) && !controller.InputLocked &&
               (controller.transform.position - director.transform.position).sqrMagnitude <= 2.9f * 2.9f;

        public void Interact(PrototypePlayerProgression progression)
        {
            if (!CanInteract(progression)) return;
            player = progression.GetComponent<PrototypePlayerController>();
            stage = progression.GetComponent<PrototypePlayerFailure>();
            player.SetInputLocked(true);
            explorationInput.SetCinematicActive(true);
            FrameConfrontation();
            previousPriority = revealCamera.Priority;
            revealCamera.Priority = 100;
            director.Play(RetreatState, 0, 0f);
            dialogueLine = 1;
            Show("You think this ends here, C-01? This facility is only one part of the program.");
        }

        private void FrameConfrontation()
        {
            Vector3 toDirector = Vector3.ProjectOnPlane(director.transform.position - player.transform.position, Vector3.up);
            Vector3 facing = toDirector.sqrMagnitude > .01f ? toDirector.normalized : -director.transform.forward;
            player.transform.rotation = Quaternion.LookRotation(facing);
            director.transform.rotation = Quaternion.LookRotation(-facing);

            Vector3 directorAim = director.transform.position + Vector3.up * 1.25f;
            Vector3 playerAim = new Vector3(player.transform.position.x, directorAim.y, player.transform.position.z);
            Vector3 focus = (directorAim + playerAim) * .5f;
            Vector3 pivot = focus + Vector3.up * .45f;
            Vector3 side = Vector3.Cross(facing, Vector3.up);
            float distance = Mathf.Lerp(2.2f, 3.4f, toDirector.magnitude / 2.9f);

            Vector3 position = revealCamera.transform.position;
            float bestScore = float.NegativeInfinity;
            for (int sign = 1; sign >= -1; sign -= 2)
            {
                // Offset toward the Director so Sheo is seen slightly from the front.
                Vector3 direction = (side * sign + facing * -.2f).normalized;
                float clearance = Physics.SphereCast(pivot, .18f, direction, out RaycastHit hit, distance,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? hit.distance : distance;
                if (clearance < .8f) continue;

                Vector3 candidate = pivot + direction * clearance;
                bool clear = !Physics.Linecast(playerAim, candidate, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
                             !Physics.Linecast(directorAim, candidate, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                // Prefer a clear view of both characters, then use clearance to break the tie.
                float score = clearance + (clear ? distance : 0f);
                if (score <= bestScore) continue;
                bestScore = score;
                position = candidate;
            }

            revealCamera.Lens.FieldOfView = 46f;
            revealCamera.ForceCameraPosition(position, Quaternion.LookRotation(focus - position));
        }

        private void Update()
        {
            if (breached && accessShutter.gameObject.activeSelf)
            {
                float progress = Mathf.Clamp01((Time.time - breachedAt) / .62f);
                float ease = 1f - (1f - progress) * (1f - progress);
                accessShutter.SetPositionAndRotation(
                    closedPosition + breachDirection * (2.2f * ease) + Vector3.up * (.25f * Mathf.Sin(progress * Mathf.PI)),
                    Quaternion.AngleAxis(82f * ease, Vector3.Cross(Vector3.up, breachDirection)) * closedRotation);
                if (progress >= 1f) accessShutter.gameObject.SetActive(false);
            }

            if (!IsRevealing || Keyboard.current == null) return;
            if (dialogueLine >= EndingLine) return;
            var keyboard = Keyboard.current;
            if (dialogueLine == ChoiceLine)
            {
                if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
                    ChooseEnding(false);
                else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
                    ChooseEnding(true);
                return;
            }

            if (!keyboard.spaceKey.wasPressedThisFrame) return;
            dialogueLine++;
            switch (dialogueLine)
            {
                case 2:
                    Show("I know. I read what you did to me, and I know where to start looking for the others.", "C-01");
                    break;
                case 3:
                    Show("And my name is Sheo, not C-01. I'm not your toy.", "SHEO");
                    break;
                case 4:
                    Show("You have the records and access to the facility controls. What are you going to do with them?");
                    break;
                case ChoiceLine:
                    directorDialogue.ShowConfrontationLine(
                        "[1] Send the evidence to the authorities\n[2] Destroy the facility", "SHEO");
                    break;
                case DirectorReplyLine:
                    Show("Damn you!");
                    break;
                case EndingLine:
                    StartCoroutine(PlayEnding(destroyFacility));
                    break;
            }
        }

        private void ChooseEnding(bool destroy)
        {
            // Save the branch now, but finish Sheo's and the Director's replies before loading it.
            destroyFacility = destroy;
            dialogueLine = SheoReplyLine;
            Show(destroy
                ? "I'll use my powers to destroy everything, and even that won't be enough."
                : "I'll leak the evidence. All of it. The world deserves to know your crimes.", "SHEO");
        }

        private void Show(string line, string speaker = "DIRECTOR")
            => directorDialogue.ShowConfrontationLine(line + "\n<size=75%>[Space] Continue</size>", speaker);

        private IEnumerator PlayEnding(bool destroy)
        {
            directorDialogue.HideRadioLine();
            // Load the shot sets alongside Ice Wing so its player and completion UI remain available.
            if (Application.CanStreamedLevelBeLoaded(PrototypeEndingSequence.ScenePath))
            {
                var load = SceneManager.LoadSceneAsync(PrototypeEndingSequence.ScenePath, LoadSceneMode.Additive);
                if (load != null) yield return load;
                var endingScene = SceneManager.GetSceneByPath(PrototypeEndingSequence.ScenePath);
                if (endingScene.isLoaded)
                {
                    foreach (var root in endingScene.GetRootGameObjects())
                    {
                        if (!root.TryGetComponent(out PrototypeEndingSequence sequence)) continue;
                        yield return sequence.Play(destroy);
                        break;
                    }
                }
            }
            string title = destroy ? "FACILITY DESTROYED" : "EVIDENCE SENT";
            string outcome = destroy
                ? "Sheo escaped before the facility collapsed. The experiments ended at this site. The other facilities remained active."
                : "Containment Log C-01 reached the authorities. The Director and the head researcher were taken into custody. The investigation turned to the other facilities.";
            if (stage != null && stage.CompleteStory(title, outcome)) EndDialogue();
        }

        private void EndDialogue()
        {
            if (!IsRevealing) return;
            dialogueLine = 0;
            directorDialogue.HideRadioLine();
            revealCamera.Priority = previousPriority;
            explorationInput.SetCinematicActive(false);
            if (player != null && player.isActiveAndEnabled) player.SetInputLocked(false);
            player = null;
        }

        private void OnDisable() => EndDialogue();

        internal string GetObjective()
            => breached ? "Enter the control room and confront the Director."
                : "Breach the control room shutter. [2] Equip Fire, [X] Fire Burst.";
    }
}
