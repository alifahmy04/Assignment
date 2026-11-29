using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeWaterCutaway : MonoBehaviour
    {
        [SerializeField] private Camera shot;
        [SerializeField] private GameObject gameplayHud;
        [SerializeField] private TMP_Text caption;
        [SerializeField] private Animator researcher;
        [SerializeField] private GameObject reinforcements;
        private PrototypePlayerController player;
        private bool wasLocked, hudWasVisible, played;
        private RectTransform dialoguePanel;
        private Camera portraitCamera;
        private RenderTexture portraitTexture;
        private Transform portraitHead;

        public void TryPlay(PrototypePlayerController controller)
        {
            if (played || !isActiveAndEnabled || controller == null || shot == null || caption == null) return;
            played = true;
            player = controller;
            wasLocked = player.InputLocked;
            hudWasVisible = gameplayHud != null && gameplayHud.activeSelf;
            player.SetInputLocked(true);
            if (gameplayHud != null) gameplayHud.SetActive(false);
            shot.enabled = true;
            if (dialoguePanel == null) BuildDialoguePanel();
            dialoguePanel.gameObject.SetActive(true);
            if (portraitCamera != null)
            {
                FramePortrait();
                portraitCamera.enabled = true;
            }
            if (researcher != null)
            {
                researcher.enabled = true;
                researcher.Play("Banging Fist", 0, 0f);
            }
            StartCoroutine(Sequence());
        }

        private IEnumerator Sequence()
        {
            const float firstLineDuration = 3.4f;
            const float pauseDuration = 1.2f;
            const float orderDuration = 6f;
            const string skipHint = "<size=65%>SPACE  Skip</size>";

            float start = Time.unscaledTime;
            while (Time.unscaledTime - start < firstLineDuration + pauseDuration + orderDuration)
            {
                if (Keyboard.current?.spaceKey.wasPressedThisFrame == true) break;
                float elapsed = Time.unscaledTime - start;
                if (elapsed < firstLineDuration)
                    caption.text = "<b>RESEARCHER</b>\nThey absorbed the Water core. We just lost the reservoir.\n" + skipHint;
                else if (elapsed < firstLineDuration + pauseDuration)
                    caption.text = skipHint;
                else
                    caption.text = "<b>RESEARCHER</b>\nSeal cryogenics. Security bots, converge on the reservoir. Stop them before they reach the lift.\n" + skipHint;
                yield return null;
            }
            Restore();
            if (reinforcements != null) reinforcements.SetActive(true);
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            Restore();
        }

        private void BuildDialoguePanel()
        {
            var panel = new GameObject("Researcher dialogue panel", typeof(RectTransform), typeof(Image));
            dialoguePanel = (RectTransform)panel.transform;
            dialoguePanel.SetParent(caption.transform.parent, false);
            dialoguePanel.anchorMin = new Vector2(.12f, .035f);
            dialoguePanel.anchorMax = new Vector2(.88f, .235f);
            dialoguePanel.offsetMin = dialoguePanel.offsetMax = Vector2.zero;
            var backdrop = panel.GetComponent<Image>();
            backdrop.color = new Color(.012f, .016f, .022f, 1f);
            backdrop.raycastTarget = false;

            if (researcher != null)
            {
                foreach (var bone in researcher.GetComponentsInChildren<Transform>())
                {
                    if (!bone.name.EndsWith(":Head", System.StringComparison.Ordinal) && bone.name != "Head") continue;
                    portraitHead = bone;
                    break;
                }
                if (portraitHead != null) BuildPortrait();
            }

            caption.rectTransform.SetParent(dialoguePanel, false);
            caption.rectTransform.anchorMin = new Vector2(portraitCamera != null ? .20f : .025f, .06f);
            caption.rectTransform.anchorMax = new Vector2(.975f, .94f);
            caption.rectTransform.offsetMin = caption.rectTransform.offsetMax = Vector2.zero;
            caption.alignment = TextAlignmentOptions.MidlineLeft;
            caption.color = Color.white;
            caption.gameObject.SetActive(true);
        }

        private void BuildPortrait()
        {
            var slot = new GameObject("Portrait slot", typeof(RectTransform));
            var slotRect = (RectTransform)slot.transform;
            slotRect.SetParent(dialoguePanel, false);
            slotRect.anchorMin = new Vector2(.016f, .08f);
            slotRect.anchorMax = new Vector2(.18f, .92f);
            slotRect.offsetMin = slotRect.offsetMax = Vector2.zero;
            var portrait = new GameObject("Researcher portrait", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
            portrait.transform.SetParent(slotRect, false);
            var aspect = portrait.GetComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspect.aspectRatio = 1f;
            portraitTexture = new RenderTexture(384, 384, 24) { name = "Researcher portrait" };
            var image = portrait.GetComponent<RawImage>();
            image.texture = portraitTexture;
            image.raycastTarget = false;

            var cameraObject = new GameObject("Researcher portrait camera");
            cameraObject.transform.SetParent(transform, false);
            portraitCamera = cameraObject.AddComponent<Camera>();
            portraitCamera.CopyFrom(shot);
            portraitCamera.enabled = false;
            portraitCamera.targetTexture = portraitTexture;
            portraitCamera.depth = shot.depth - 1;
            portraitCamera.aspect = 1f;
            portraitCamera.orthographic = false;
            portraitCamera.fieldOfView = 38f;
            portraitCamera.nearClipPlane = .04f;
            portraitCamera.farClipPlane = 1.15f;
            portraitCamera.backgroundColor = new Color(.045f, .065f, .09f, 1f);
            portraitCamera.clearFlags = CameraClearFlags.SolidColor;
        }

        private void LateUpdate()
        {
            if (portraitCamera != null && portraitCamera.enabled) FramePortrait();
        }

        private void FramePortrait()
        {
            var actor = researcher.transform;
            Vector3 focus = portraitHead.position + Vector3.up * .06f;
            Vector3 offset = actor.forward * .66f + actor.right * .22f + Vector3.up * .04f;
            portraitCamera.transform.position = focus + offset;
            portraitCamera.transform.LookAt(focus);
        }

        private void OnDestroy()
        {
            if (portraitTexture != null)
            {
                portraitTexture.Release();
                Destroy(portraitTexture);
            }
        }

        private void Restore()
        {
            if (player == null) return;
            if (shot != null) shot.enabled = false;
            if (researcher != null) researcher.enabled = false;
            if (dialoguePanel != null) dialoguePanel.gameObject.SetActive(false);
            if (portraitCamera != null) portraitCamera.enabled = false;
            if (gameplayHud != null) gameplayHud.SetActive(hudWasVisible);
            player.SetInputLocked(wasLocked);
            player = null;
        }
    }
}
