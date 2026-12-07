using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UserInterface
{
    public class GameOver : MonoBehaviour
    {
        [Header("Setting")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text resultText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private Button reTryButton;
        [SerializeField] private Button quitButton;

        [Header("Score-based Messages (Game Clear)")]
        private const string HighTierMessage = "Excellent!\n You're a true recycling master!";
        private const string MidTierMessage = "Good job!\n You've helped make the environment cleaner.";
        private const string LowTierMessage = "All trash collected, but...\n Try aiming for a higher score next time!";

        private void Awake()
        {
            canvasGroup.alpha = 0;
            
            reTryButton.onClick.AddListener(OnRetryButtonClicked);
            quitButton.onClick.AddListener(OnQuitButtonClicked);
        }

        private void OnDisable()
        {
            reTryButton.onClick.RemoveAllListeners();
            quitButton.onClick.RemoveAllListeners();
        }

        public void SetResultText(int finalScore, int totalElements)
        {
            var sectionSize  = totalElements / 3;
            
            if (finalScore >= sectionSize * 2)
            {
                SoundManager.Instance?.PlaySfx(SfxPlayType.A);
                resultText.text = HighTierMessage;
                resultText.color = Color.green;
            }
            else if (finalScore >= sectionSize)
            {
                SoundManager.Instance?.PlaySfx(SfxPlayType.B);
                resultText.text = MidTierMessage;
                resultText.color = Color.darkGoldenRod;
            }
            else
            {
                SoundManager.Instance?.PlaySfx(SfxPlayType.C);
                resultText.text = LowTierMessage;
                resultText.color = Color.softRed;
            }
            
            scoreText.text = "Score\t" + finalScore;
        }

        public void Show()
        {
            if (canvasGroup is null) return;

            // lock player look
            GameManager.Instance.gameStart = false;
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        private void OnRetryButtonClicked()
        {
            GameManager.Instance.ClearFlags();
            SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
        }

        private void OnQuitButtonClicked()
        {
#if  UNITY_EDITOR
            if (Application.isBatchMode)
            {
                UnityEditor.EditorApplication.Exit(0);
            }
            else
            {
                UnityEditor.EditorApplication.isPlaying = false;
            }
#else
            Application.Quit();
#endif
        }
    }
}