using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ElementalAnomaly.Prototype
{
    public sealed class PrototypeMainMenu : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private TMP_Text status;
        [SerializeField] private string firstSector = "Assets/Scenes/SampleScene.unity";

        private bool loading;

        private void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            startButton.onClick.AddListener(StartGame);
            quitButton.onClick.AddListener(Quit);
        }

        private void StartGame()
        {
            if (loading) return;
            loading = true;
            SetControls(false, "Loading...");

            try
            {
                var operation = SceneManager.LoadSceneAsync(firstSector, LoadSceneMode.Single);
                if (operation != null) return;
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception, this);
            }

            loading = false;
            SetControls(true, "Could not load the game. Try again.");
        }

        private void SetControls(bool enabled, string message)
        {
            startButton.interactable = enabled;
            quitButton.interactable = enabled;
            status.text = message;
        }

        private void Quit()
        {
            if (loading) return;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
