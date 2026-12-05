
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
using Zenject;

public class PauseUI : MonoBehaviour
{
    private const int SkipCost = 5;
    private const int TotalLevels = 6;

    [Header("Pause Panel")]
    [SerializeField] private GameObject pausePanel;

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button menuButton;

    [Header("Skip Level")]
    [SerializeField] private Button skipButton;
    [SerializeField] private GameObject skipConfirmPanel;
    [SerializeField] private Button confirmSkipButton;
    [SerializeField] private Button cancelSkipButton;
    [SerializeField] private TMP_Text memoriesText;

    [Header("Level")]
    [SerializeField] private LevelLoader levelLoader;

    [Header("Debug Restart")]
    [SerializeField] private float restartHoldDuration = 1.5f;

    private SaveService saveService;

    private InputAction pauseAction;
    private InputAction restartAction;

    private bool isPaused;
    private bool restartKeyHeld;
    private bool restartTriggered;

    private float restartHoldStartTime;

    [Inject]
    private void Construct(SaveService service)
    {
        saveService = service;
    }

    private void Awake()
    {
        if (pausePanel == null)
        {
            Debug.LogError("PauseUI: Pause Panel is not assigned!", this);
            return;
        }

        pausePanel.SetActive(false);
        isPaused = false;

        if (skipConfirmPanel != null)
            skipConfirmPanel.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartLevel);

        if (menuButton != null)
            menuButton.onClick.AddListener(ReturnToMenu);

        if (skipButton != null)
            skipButton.onClick.AddListener(OpenSkipConfirmation);

        if (confirmSkipButton != null)
            confirmSkipButton.onClick.AddListener(ConfirmSkipLevel);

        if (cancelSkipButton != null)
            cancelSkipButton.onClick.AddListener(CancelSkipLevel);
    }

    private void Start()
    {
        UpdateSkipUI();
    }

    private void OnEnable()
    {
        pauseAction = new InputAction(
            "Pause",
            InputActionType.Button
        );

        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.AddBinding("<Keyboard>/tab");

        pauseAction.performed += OnPausePressed;
        pauseAction.Enable();

        restartAction = new InputAction(
            "DebugRestart",
            InputActionType.Button,
            "<Keyboard>/backquote"
        );

        restartAction.started += OnRestartKeyPressed;
        restartAction.canceled += OnRestartKeyReleased;
        restartAction.Enable();
    }

    private void Update()
    {
        if (!restartKeyHeld || restartTriggered)
            return;

        float heldTime = Time.unscaledTime - restartHoldStartTime;

        if (heldTime >= restartHoldDuration)
        {
            restartTriggered = true;
            Debug.Log("Debug restart triggered!");
            RestartLevel();
        }
    }

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    private void OnRestartKeyPressed(InputAction.CallbackContext context)
    {
        restartKeyHeld = true;
        restartTriggered = false;
        restartHoldStartTime = Time.unscaledTime;
    }

    private void OnRestartKeyReleased(InputAction.CallbackContext context)
    {
        restartKeyHeld = false;
        restartTriggered = false;
    }

    private void TogglePause()
    {
        if (pausePanel == null)
            return;

        isPaused = !isPaused;

        pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;

        if (isPaused)
        {
            UpdateSkipUI();
        }
        else if (skipConfirmPanel != null)
        {
            skipConfirmPanel.SetActive(false);
        }
    }

    private void UpdateSkipUI()
    {
        if (saveService == null)
        {
            Debug.LogError("PauseUI: SaveService was not injected!", this);
            return;
        }

        int currentLevel = saveService.Data.currentLevel;
        int memories = saveService.Data.totalMemories;

        bool canSkip = currentLevel < TotalLevels &&
                       memories >= SkipCost;

        if (skipButton != null)
            skipButton.interactable = canSkip;

        if (memoriesText != null)
            memoriesText.text = "Memories: " + memories;
    }

    private void OpenSkipConfirmation()
    {
        if (saveService == null)
            return;

        int currentLevel = saveService.Data.currentLevel;

        if (currentLevel >= TotalLevels)
        {
            Debug.Log("The last level cannot be skipped.");
            return;
        }

        if (saveService.Data.totalMemories < SkipCost)
        {
            Debug.Log("Not enough memories!");
            return;
        }

        if (skipConfirmPanel != null)
            skipConfirmPanel.SetActive(true);

        UpdateSkipUI();
    }

    private void ConfirmSkipLevel()
    {
        if (saveService == null)
            return;

        int currentLevel = saveService.Data.currentLevel;

        bool skipped = saveService.SkipLevel(
            currentLevel,
            SkipCost
        );

        if (!skipped)
        {
            Debug.LogWarning("Could not skip the level.");
            UpdateSkipUI();

            if (skipConfirmPanel != null)
                skipConfirmPanel.SetActive(false);

            return;
        }

        Time.timeScale = 1f;

        Debug.Log(
            "Level " + currentLevel +
            " skipped. Memories spent: " + SkipCost
        );

        SceneManager.LoadScene("GameScene");
    }

    private void CancelSkipLevel()
    {
        if (skipConfirmPanel != null)
            skipConfirmPanel.SetActive(false);
    }

    private void RestartLevel()
    {
        Time.timeScale = 1f;

        if (levelLoader != null)
        {
            levelLoader.RestartCurrentLevel();
        }
        else
        {
            Debug.LogError("PauseUI: LevelLoader is not assigned!", this);
        }
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePressed;
            pauseAction.Disable();
            pauseAction.Dispose();
            pauseAction = null;
        }

        if (restartAction != null)
        {
            restartAction.started -= OnRestartKeyPressed;
            restartAction.canceled -= OnRestartKeyReleased;
            restartAction.Disable();
            restartAction.Dispose();
            restartAction = null;
        }

        restartKeyHeld = false;
        restartTriggered = false;
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartLevel);

        if (menuButton != null)
            menuButton.onClick.RemoveListener(ReturnToMenu);

        if (skipButton != null)
            skipButton.onClick.RemoveListener(OpenSkipConfirmation);

        if (confirmSkipButton != null)
            confirmSkipButton.onClick.RemoveListener(ConfirmSkipLevel);

        if (cancelSkipButton != null)
            cancelSkipButton.onClick.RemoveListener(CancelSkipLevel);
    }
}
