using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ElementalAnomaly.Prototype
{
    [DefaultExecutionOrder(150)]
    // Displays acquired equipment and evidence, and pauses the scene while the player reads.
    public sealed class PrototypeLoreInventory : MonoBehaviour
    {
        private enum Item { None, Baton, Badge, Log }

        private static readonly Color CardColor = new Color32(33, 48, 60, 255);
        private static readonly Color SelectedColor = new Color32(50, 76, 93, 255);

        [SerializeField] private GameObject overlay;
        [SerializeField] private GameObject contents;
        [SerializeField] private GameObject emptyMessage;
        [SerializeField] private Button batonCard;
        [SerializeField] private Button badgeCard;
        [SerializeField] private Button recordCard;
        [SerializeField] private TMP_Text details;

        private PrototypePlayerProgression progression;
        private PrototypePlayerController player;
        private PrototypeMeleeWeapon melee;
        private PrototypePlayerFailure stage;
        private PrototypeCinemachineExploration cameraInput;
        private Item selectedItem;
        private string report;
        private bool autoOpenLog;
        private bool logSeen;
        private bool open;
        private bool resumeCamera;
        private bool previousAudioPause;
        private float previousTimeScale;
        private CursorLockMode previousCursorLock;
        private bool previousCursorVisible;

        private void Awake()
        {
            batonCard.onClick.AddListener(() => Select(Item.Baton));
            badgeCard.onClick.AddListener(() => Select(Item.Badge));
            recordCard.onClick.AddListener(() => Select(Item.Log));
        }

        internal void Bind(PrototypePlayerProgression owner, string log, bool showOnPickup)
        {
            progression = owner;
            report = log;
            autoOpenLog = showOnPickup;
            if (owner == null) return;
            player = owner.GetComponent<PrototypePlayerController>();
            melee = owner.GetComponent<PrototypeMeleeWeapon>();
            stage = owner.GetComponent<PrototypePlayerFailure>();
            if (stage != null) cameraInput = stage.cameraInput;
        }

        private void Update()
        {
            bool tabPressed = Keyboard.current?.tabKey.wasPressedThisFrame == true;
            if (open)
            {
                if (tabPressed) Close();
                return;
            }

            if (progression == null || player == null || player.InputLocked || Time.timeScale <= 0f ||
                (stage != null && (stage.HasFailed || stage.HasCompleted))) return;
            // Only the pickup scene requests auto-open. Carrying the log into Ice should not interrupt arrival.
            bool showNewLog = autoOpenLog && !logSeen && progression.HasExperimentRecords;
            if (tabPressed || showNewLog) Open(showNewLog);
        }

        private void Open(bool showNewLog)
        {
            bool hasBaton = melee != null && melee.IsEquipped;
            bool hasBadge = progression.HasIceBadge;
            bool hasLog = progression.HasExperimentRecords;
            bool hasItems = hasBaton || hasBadge || hasLog;
            contents.SetActive(hasItems);
            emptyMessage.SetActive(!hasItems);
            batonCard.gameObject.SetActive(hasBaton);
            badgeCard.gameObject.SetActive(hasBadge);
            recordCard.gameObject.SetActive(hasLog);
            Button previousCard = GetCard(selectedItem);
            if (showNewLog || previousCard == null || !previousCard.gameObject.activeSelf)
                selectedItem = hasLog ? Item.Log : hasBadge ? Item.Badge : hasBaton ? Item.Baton : Item.None;
            logSeen |= hasLog;

            open = true;
            // Preserve global pause and cursor settings so closing the overlay can restore them.
            player.SetInputLocked(true);
            resumeCamera = cameraInput != null && cameraInput.enabled;
            if (resumeCamera) cameraInput.enabled = false;
            previousTimeScale = Time.timeScale;
            previousAudioPause = AudioListener.pause;
            previousCursorLock = Cursor.lockState;
            previousCursorVisible = Cursor.visible;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            overlay.SetActive(true);
            Select(selectedItem);
            Button card = GetCard(selectedItem);
            EventSystem.current?.SetSelectedGameObject(card != null ? card.gameObject : null);
        }

        private Button GetCard(Item item) => item switch
        {
            Item.Baton => batonCard,
            Item.Badge => badgeCard,
            Item.Log => recordCard,
            _ => null
        };

        private void Select(Item item)
        {
            selectedItem = item;
            batonCard.image.color = item == Item.Baton ? SelectedColor : CardColor;
            badgeCard.image.color = item == Item.Badge ? SelectedColor : CardColor;
            recordCard.image.color = item == Item.Log ? SelectedColor : CardColor;
            details.text = item switch
            {
                Item.Baton => "<b>GUARD BATON</b>\n\nA security baton found outside containment. Press 1 to equip it, then use left click or Enter to swing.",
                Item.Badge => "<b>ICE WING MAINTENANCE BADGE</b>\n\nShared credentials from the Water lab office. The badge clears the maintenance lift to Ice Wing.",
                Item.Log => report,
                _ => string.Empty
            };
        }

        private void Close()
        {
            if (!open) return;
            open = false;
            var events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject != null &&
                events.currentSelectedGameObject.transform.IsChildOf(overlay.transform))
                events.SetSelectedGameObject(null);
            overlay.SetActive(false);
            Time.timeScale = previousTimeScale;
            AudioListener.pause = previousAudioPause;
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisible;
            // Failure and completion own the input lock once either screen takes over.
            if (stage != null && (stage.HasFailed || stage.HasCompleted)) return;
            if (player != null) player.SetInputLocked(false);
            if (resumeCamera && cameraInput != null) cameraInput.enabled = true;
        }

        private void OnDisable() => Close();
    }
}
