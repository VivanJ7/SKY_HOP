
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Ready,
        Playing,
        Paused,
        Dying,
        GameOver
    }

    public GameState CurrentState { get; private set; }

    public bool IsGameOver =>
        CurrentState == GameState.GameOver;

    public bool IsMainMenuOpen { get; private set; } = true;

    public int Score { get; private set; }
    public int BestScore { get; private set; }

    private const string BestScoreKey = "FlappyBird_BestScore";

    private static bool restartDirectlyIntoGame;

    [Header("Menu References")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject gameplayWorldRoot;

    [Header("Gameplay UI References")]
    [SerializeField] private GameObject readyText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseButton;

    [Header("Resume Countdown")]
    [SerializeField] private TMP_Text resumeCountdownText;

    private Coroutine resumeCountdownCoroutine;

    [Header("Score UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private TMP_Text menuBestScoreText;
    [SerializeField] private ScorePopAnimation scorePopAnimation;
    [SerializeField] private ScorePopupAnimation scorePopupAnimation;
    [SerializeField] private NewBestCelebration newBestCelebration;

    [Header("Visual Effects")]
    [SerializeField] private HitFlashController hitFlashController;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private ParticleSystem collisionParticles;
    [SerializeField] private Transform birdTransform;

    [Header("Death Sequence")]
    [SerializeField] private float gameOverDelay = 1.2f;

    private bool isRestarting;
    private bool startDirectlyIntoGame;
    private bool newBestCelebrationShown;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        startDirectlyIntoGame = restartDirectlyIntoGame;
        restartDirectlyIntoGame = false;

        CurrentState = GameState.Ready;
        IsMainMenuOpen = !startDirectlyIntoGame;

        Score = 0;
        BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);

        newBestCelebrationShown = false;
    }

    private void Start()
    {
        if (gameplayWorldRoot != null)
            gameplayWorldRoot.SetActive(startDirectlyIntoGame);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(!startDirectlyIntoGame);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (readyText != null)
            readyText.SetActive(startDirectlyIntoGame);

        if (scoreText != null)
            scoreText.gameObject.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (pauseButton != null)
            pauseButton.SetActive(false);

        if (resumeCountdownText != null)
        {
            resumeCountdownText.gameObject.SetActive(false);
            resumeCountdownText.transform.localScale = Vector3.one;
        }

        if (collisionParticles != null)
        {
            collisionParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        UpdateScoreUI();
        UpdateMenuBestScore();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        bool backPressed =
            keyboard.escapeKey.wasPressedThisFrame ||
            keyboard.backspaceKey.wasPressedThisFrame;

        if (backPressed)
        {
            HandleBackButton();
            return;
        }

        if (IsMainMenuOpen ||
            (settingsPanel != null && settingsPanel.activeSelf))
        {
            return;
        }

        if (CurrentState == GameState.GameOver &&
            keyboard.spaceKey.wasPressedThisFrame)
        {
            RestartGame();
        }

        if (CurrentState == GameState.Playing &&
            keyboard.pKey.wasPressedThisFrame)
        {
            PauseGame();
        }
        else if (CurrentState == GameState.Paused &&
                 keyboard.pKey.wasPressedThisFrame)
        {
            ResumeGame();
        }
    }

    private void HandleBackButton()
    {
        if (settingsPanel != null && settingsPanel.activeSelf)
        {
            CloseSettings();
            return;
        }

        switch (CurrentState)
        {
            case GameState.Playing:
                PauseGame();
                break;

            case GameState.Paused:
                ResumeGame();
                break;

            case GameState.GameOver:
                ReturnToMainMenu();
                break;

            case GameState.Ready:
            case GameState.Dying:
                break;
        }
    }

    public void PlayFromMenu()
    {
        if (!IsMainMenuOpen ||
            CurrentState != GameState.Ready)
            return;

        IsMainMenuOpen = false;

        if (gameplayWorldRoot != null)
            gameplayWorldRoot.SetActive(true);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (readyText != null)
            readyText.SetActive(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayStart();
    }

    public void OpenSettings()
    {
        if (!IsMainMenuOpen)
            return;

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUIClick();
    }

    public void CloseSettings()
    {
        if (!IsMainMenuOpen)
            return;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        UpdateMenuBestScore();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUIClick();
    }

    public void StartGame()
    {
        if (IsMainMenuOpen ||
            CurrentState != GameState.Ready)
            return;

        CurrentState = GameState.Playing;

        if (readyText != null)
            readyText.SetActive(false);

        if (scoreText != null)
            scoreText.gameObject.SetActive(true);

        if (pauseButton != null)
            pauseButton.SetActive(true);
    }

    public void AddScore()
    {
        if (CurrentState != GameState.Playing)
            return;

        Score++;

        bool achievedNewBest = Score > BestScore;

        if (achievedNewBest)
        {
            BestScore = Score;

            PlayerPrefs.SetInt(BestScoreKey, BestScore);
            PlayerPrefs.Save();

            UpdateMenuBestScore();

            if (!newBestCelebrationShown)
            {
                if (newBestCelebration != null)
                    newBestCelebration.PlayCelebration();

                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlayNewBest();

                newBestCelebrationShown = true;
            }
        }

        UpdateScoreUI();

        if (scorePopAnimation != null)
            scorePopAnimation.PlayPop();

        if (scorePopupAnimation != null)
            scorePopupAnimation.PlayPopup();
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing)
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUIClick();

        CurrentState = GameState.Paused;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused)
            return;

        if (resumeCountdownCoroutine != null)
            return;

        resumeCountdownCoroutine =
            StartCoroutine(ResumeCountdownRoutine());
    }

    private IEnumerator ResumeCountdownRoutine()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (resumeCountdownText != null)
            resumeCountdownText.gameObject.SetActive(true);

        for (int count = 3; count >= 1; count--)
        {
            if (resumeCountdownText != null)
            {
                resumeCountdownText.text = count.ToString();

                yield return StartCoroutine(
                    AnimateCountdownNumber()
                );
            }
            else
            {
                yield return new WaitForSecondsRealtime(1f);
            }
        }

        if (resumeCountdownText != null)
        {
            resumeCountdownText.gameObject.SetActive(false);
            resumeCountdownText.transform.localScale = Vector3.one;
        }

        Time.timeScale = 1f;
        AudioListener.pause = false;

        CurrentState = GameState.Playing;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUIClick();

        resumeCountdownCoroutine = null;
    }

    private IEnumerator AnimateCountdownNumber()
    {
        float duration = 1f;
        float elapsed = 0f;

        Vector3 startScale = Vector3.one * 0.4f;
        Vector3 peakScale = Vector3.one * 1.2f;
        Vector3 endScale = Vector3.one;

        Color originalColor = resumeCountdownText.color;

        resumeCountdownText.transform.localScale = startScale;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            if (t < 0.55f)
            {
                float progress = t / 0.55f;

                float eased =
                    1f - Mathf.Pow(1f - progress, 3f);

                resumeCountdownText.transform.localScale =
                    Vector3.Lerp(startScale, peakScale, eased);
            }
            else
            {
                float progress = (t - 0.55f) / 0.45f;

                float eased =
                    progress * progress * (3f - 2f * progress);

                resumeCountdownText.transform.localScale =
                    Vector3.Lerp(peakScale, endScale, eased);
            }

            float alpha = Mathf.Clamp01(t / 0.18f);

            resumeCountdownText.color = new Color(
                originalColor.r,
                originalColor.g,
                originalColor.b,
                alpha
            );

            yield return null;
        }

        resumeCountdownText.transform.localScale = endScale;
        resumeCountdownText.color = originalColor;
    }

    private void CancelResumeCountdown()
    {
        if (resumeCountdownCoroutine != null)
        {
            StopCoroutine(resumeCountdownCoroutine);
            resumeCountdownCoroutine = null;
        }

        if (resumeCountdownText != null)
        {
            resumeCountdownText.gameObject.SetActive(false);
            resumeCountdownText.transform.localScale = Vector3.one;
        }
    }

    public void RestartFromPause()
    {
        if (CurrentState != GameState.Paused)
            return;

        CancelResumeCountdown();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        RestartGame();
    }

    public void BeginDeath()
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = GameState.Dying;

        if (pauseButton != null)
            pauseButton.SetActive(false);

        if (hitFlashController != null)
            hitFlashController.PlayFlash();

        if (cameraShake != null)
            cameraShake.PlayShake();

        PlayCollisionParticles();

        CancelInvoke(nameof(GameOver));
        Invoke(nameof(GameOver), gameOverDelay);
    }

    private void PlayCollisionParticles()
    {
        if (collisionParticles == null)
            return;

        if (birdTransform != null)
        {
            collisionParticles.transform.position =
                birdTransform.position;
        }

        collisionParticles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        collisionParticles.Play();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = Score.ToString();

        if (finalScoreText != null)
            finalScoreText.text = "SCORE: " + Score;

        if (bestScoreText != null)
            bestScoreText.text = "BEST: " + BestScore;
    }

    private void UpdateMenuBestScore()
    {
        if (menuBestScoreText != null)
            menuBestScoreText.text = "BEST SCORE: " + BestScore;
    }

    public void GameOver()
    {
        if (CurrentState == GameState.GameOver)
            return;

        CancelInvoke(nameof(GameOver));
        CancelResumeCountdown();

        CurrentState = GameState.GameOver;

        if (pauseButton != null)
            pauseButton.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        UpdateScoreUI();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOver();
    }

    public void RestartGame()
    {
        if (isRestarting)
            return;

        isRestarting = true;

        CancelResumeCountdown();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUIClick();

        CancelInvoke(nameof(GameOver));

        restartDirectlyIntoGame = true;

        StartCoroutine(ReloadAfterClick());
    }

    public void ReturnToMainMenu()
    {
        if (isRestarting)
            return;

        isRestarting = true;

        CancelResumeCountdown();

        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayUIClick();

        CancelInvoke(nameof(GameOver));

        restartDirectlyIntoGame = false;

        StartCoroutine(ReloadAfterClick());
    }

    private IEnumerator ReloadAfterClick()
    {
        yield return new WaitForSecondsRealtime(0.15f);

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    [ContextMenu("Reset Best Score")]
    public void ResetBestScore()
    {
        BestScore = 0;

        PlayerPrefs.SetInt(BestScoreKey, 0);
        PlayerPrefs.Save();

        UpdateScoreUI();
        UpdateMenuBestScore();

        Debug.Log("SKY HOP: Best score reset to 0.");
    }
}
