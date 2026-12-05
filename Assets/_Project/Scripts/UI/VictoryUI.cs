
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Zenject;

public class VictoryUI : MonoBehaviour
{
    [Header("Victory Panel")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Button menuButton;

    [Header("Defeat Panel")]
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private Button defeatMenuButton;

    private SaveService saveService;
    private SignalBus signalBus;
    private bool progressSaved;

    [Inject]
    private void Construct(SaveService service, SignalBus bus)
    {
        saveService = service;
        signalBus = bus;

        signalBus.Subscribe<LevelCompletedSignal>(ShowVictory);
        signalBus.Subscribe<LevelFailedSignal>(ShowDefeat);
    }

    private void Awake()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (defeatPanel != null)
            defeatPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (menuButton != null)
            menuButton.onClick.AddListener(ReturnToMenu);

        if (defeatMenuButton != null)
            defeatMenuButton.onClick.AddListener(ReturnToMenu);
    }

    private void OnDisable()
    {
        if (menuButton != null)
            menuButton.onClick.RemoveListener(ReturnToMenu);

        if (defeatMenuButton != null)
            defeatMenuButton.onClick.RemoveListener(ReturnToMenu);
    }

    private void OnDestroy()
    {
        if (signalBus != null)
        {
            signalBus.Unsubscribe<LevelCompletedSignal>(ShowVictory);
            signalBus.Unsubscribe<LevelFailedSignal>(ShowDefeat);
        }
    }

    private void ShowVictory(LevelCompletedSignal signal)
    {
        if (progressSaved)
            return;

        progressSaved = true;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        if (saveService == null)
        {
            Debug.LogError("VictoryUI: SaveService was not injected!");
            return;
        }

        saveService.CompleteLevel(signal.LevelNumber);

        saveService.AwardMemories(
            signal.LevelNumber,
            signal.MemoriesAwarded
        );

        Debug.Log(
            "Level " + signal.LevelNumber +
            " completed! Memories earned: " +
            signal.MemoriesAwarded
        );

        Time.timeScale = 0f;
    }

    private void ShowDefeat(LevelFailedSignal signal)
    {
        if (defeatPanel != null)
            defeatPanel.SetActive(true);
        else
            Debug.LogError("VictoryUI: Defeat Panel is not assigned!");

        Time.timeScale = 0f;
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
