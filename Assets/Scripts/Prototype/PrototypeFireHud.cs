using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeFireHud : MonoBehaviour
    {
        public PrototypePlayerProgression progression;
        public PrototypeFireCombat combat;
        public GameObject meter;
        public RectTransform fill;
        public TMP_Text status;
        public TMP_Text charges;
        public GameObject reticle;
        public PrototypePlayerHealth health;
        public GameObject healthMeter;
        public RectTransform healthFill;
        public TMP_Text healthText;
        public GameObject interactionPanel;
        public TMP_Text interactionText;
        [SerializeField] private PrototypeWaterRecords waterRecords;
        [SerializeField] private TMP_Text waterObjective;
        [SerializeField] private PrototypeLoreInventory inventory;
        [SerializeField] private string arrivalObjective;
        [SerializeField] private PrototypeIceArrival iceArrival;
        [SerializeField] private PrototypeIceCoreEncounter iceEncounter;
        [SerializeField] private PrototypeIceControlRoom controlRoom;
        [SerializeField, TextArea] private string carriedReport;
        private PrototypeMeleeWeapon melee;
        private PrototypePlayerController player;
        private PrototypeFireInteractor interactor;
        private Graphic chargeFillGraphic;
        private Color fireFillColor;
        private Canvas gameplayCanvas;
        private PrototypeFireBurst fireBurst;
        private void Start()
        {
            if (progression != null) melee = progression.GetComponent<PrototypeMeleeWeapon>();
            if (progression != null) player = progression.GetComponent<PrototypePlayerController>();
            if (progression != null) interactor = progression.GetComponent<PrototypeFireInteractor>();
            if (fill != null) chargeFillGraphic = fill.GetComponent<Graphic>();
            if (chargeFillGraphic != null) fireFillColor = chargeFillGraphic.color;
            if (inventory != null) inventory.Bind(progression, waterRecords != null ? waterRecords.Report : carriedReport, waterRecords != null);
            if (iceArrival != null)
            {
                gameplayCanvas = GetComponent<Canvas>();
                if (progression != null) fireBurst = progression.GetComponent<PrototypeFireBurst>();
                SetUpCompactIceHud();
            }
        }

        private void SetUpCompactIceHud()
        {
            var combatPanel = (RectTransform)status.transform.parent;
            combatPanel.sizeDelta = new Vector2(252f, 84f);
            status.rectTransform.anchoredPosition = new Vector2(14f, 8f);
            status.rectTransform.sizeDelta = new Vector2(224f, 30f);
            status.enableAutoSizing = true;
            status.fontSizeMin = 14f;
            status.fontSizeMax = 20f;

            var chargeMeter = (RectTransform)charges.transform.parent;
            chargeMeter.anchoredPosition = new Vector2(14f, 42f);
            chargeMeter.sizeDelta = new Vector2(224f, chargeMeter.sizeDelta.y);
            var chargeTrack = (RectTransform)fill.parent;
            chargeTrack.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 224f);
            charges.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 224f);
            if (healthMeter != null && healthFill != null && healthText != null)
            {
                var healthPanel = (RectTransform)healthMeter.transform;
                healthPanel.anchoredPosition = new Vector2(24f, 116f);
                healthPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 252f);
                ((RectTransform)healthText.transform.parent).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 224f);
                ((RectTransform)healthFill.parent).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 224f);
                healthText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 224f);
            }
            if (interactionPanel != null)
            {
                var prompt = (RectTransform)interactionPanel.transform;
                prompt.sizeDelta = new Vector2(408f, 54f);
                prompt.anchoredPosition = new Vector2(0f, 32f);
                if (interactionText != null)
                {
                    interactionText.enableAutoSizing = true;
                    interactionText.fontSizeMin = 15f;
                    interactionText.fontSizeMax = 22f;
                }
            }
            if (waterObjective != null)
            {
                ((RectTransform)waterObjective.transform.parent).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 412f);
                waterObjective.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 384f);
                waterObjective.enableAutoSizing = true;
                waterObjective.fontSizeMin = 15f;
                waterObjective.fontSizeMax = 22f;
            }
        }
        private void Update()
        {
            if (progression == null || combat == null || meter == null || reticle == null || fill == null || charges == null || status == null) return;
            bool showWater = combat.WaterMode && progression.WaterUnlocked;
            bool showIce = combat.IceMode && progression.IceUnlocked;
            meter.SetActive(progression.FireUnlocked || showWater || showIce);
            reticle.SetActive(player == null || !player.InputLocked);
            int currentCharges = showIce ? progression.IceCharges : showWater ? progression.WaterCharges : progression.FireCharges;
            int maximumCharges = showIce ? progression.MaximumIceCharges : showWater ? progression.MaximumWaterCharges : progression.MaximumFireCharges;
            fill.anchorMax = new Vector2((float)currentCharges / Mathf.Max(1, maximumCharges), 1f);
            string element = showIce ? "ICE" : showWater ? "WATER" : "FIRE";
            charges.text = $"{element}  {currentCharges} / {maximumCharges}";
            if (chargeFillGraphic != null)
                chargeFillGraphic.color = showIce ? new Color(.65f, .89f, 1f) : showWater ? new Color(.24f, .68f, 1f) : fireFillColor;
            if (health != null && healthMeter != null && healthFill != null && healthText != null)
            {
                healthMeter.SetActive(true);
                healthFill.anchorMax = new Vector2((float)health.CurrentHealth / health.MaximumHealth, 1f);
                healthText.text = $"HP  {health.CurrentHealth} / {health.MaximumHealth}";
            }
            status.text = iceArrival != null ? GetCompactCombatStatus(showWater, showIce)
                : player != null && player.InputLocked
                ? "FIRE RESTORATION | Security override in progress"
                : melee != null && !melee.IsEquipped && !progression.FireUnlocked
                    ? "UNARMED | Locate the Guard Baton"
                : !string.IsNullOrEmpty(combat.Message) ? combat.Message :
                showIce ? "ICE | Left click to freeze" :
                showWater ? $"WATER CANNON | Hold left click (up to {PrototypeWaterCannon.MaxBurstSeconds:0.0}s)\n1: Guard Baton | 2: Fire" :
                (!progression.FireUnlocked ? "FIRE SUPPRESSED | Reach the reactor\nMELEE | Left click to attack" :
                (combat.FireMode ? "FIRE | Left click to shoot | 1: Guard Baton" :
                    melee != null && !melee.IsEquipped ? "UNARMED | 2: Fire" : "MELEE | Left click to attack | 2: Fire") +
                (progression.WaterUnlocked ? "\n3: Water Cannon" : "\nAbsorb fire at glowing vents to recharge"));
            UpdateObjective();
        }

        private string GetCompactCombatStatus(bool showWater, bool showIce)
        {
            if (!string.IsNullOrEmpty(combat.Message)) return combat.Message;
            if (showIce) return "Ice | LMB Freeze";
            string equipped = showWater ? "Water Cannon" : combat.FireMode ? "Fire equipped"
                : melee != null && melee.IsEquipped ? "Guard Baton equipped" : "Unarmed";
            return combat.FireMode && fireBurst != null && fireBurst.Unlocked ? equipped + "  |  X Burst" : equipped;
        }

        private void UpdateObjective()
        {
            if (waterObjective != null)
                waterObjective.text = waterRecords != null ? waterRecords.GetObjective(progression)
                    : controlRoom != null && iceEncounter != null && iceEncounter.IsCleared ? controlRoom.GetObjective()
                    : iceEncounter != null && iceEncounter.HasStarted ? iceEncounter.GetObjective()
                    : iceArrival != null ? iceArrival.GetObjective(combat.FireMode, progression.IceUnlocked) : arrivalObjective;
        }

        private void LateUpdate()
        {
            if (gameplayCanvas != null)
                gameplayCanvas.enabled = !iceArrival.IsSpeaking && (controlRoom == null || !controlRoom.IsRevealing);
            if (interactionPanel == null || interactionText == null) return;
            string prompt = interactor != null && interactor.isActiveAndEnabled &&
                (player == null || !player.InputLocked) ? interactor.CurrentPrompt : string.Empty;
            bool visible = !string.IsNullOrEmpty(prompt);
            if (interactionPanel.activeSelf != visible) interactionPanel.SetActive(visible);
            if (!visible) return;
            if (interactionText.text != prompt) interactionText.text = prompt;
            interactionText.color = interactor.InteractionAvailable ? Color.white : new Color(1f, 0.8f, 0.5f);
        }

        private void OnDisable()
        {
            if (interactionPanel != null) interactionPanel.SetActive(false);
        }
    }
}
