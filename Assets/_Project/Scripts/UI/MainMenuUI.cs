
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Zenject;

public class MainMenuUI : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;

    [Header("Memories UI")]
    [SerializeField] private TMP_Text memoriesText;

    private SaveService saveService;

    [Inject]
    private void Construct(SaveService service)
    {
        saveService = service;
    }

    private void Awake()
    {
        if (playButton != null)
            playButton.onClick.AddListener(OpenLevelSelect);
        else
            Debug.LogError("MainMenuUI: Play Button is not assigned!");

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);
        else
            Debug.LogError("MainMenuUI: Exit Button is not assigned!");
    }

    private void Start()
    {
        // Резервное получение SaveService из ProjectContext.
        if (saveService == null)
        {
            try
            {
                saveService =
                    ProjectContext.Instance.Container.Resolve<SaveService>();
            }
            catch (System.Exception exception)
            {
                Debug.LogError(
                    "MainMenuUI: Cannot resolve SaveService from ProjectContext! "
                    + exception.Message
                );
            }
        }

        UpdateMemoriesDisplay();
    }

    private void OnDestroy()
    {
        if (playButton != null)
            playButton.onClick.RemoveListener(OpenLevelSelect);

        if (exitButton != null)
            exitButton.onClick.RemoveListener(ExitGame);
    }

    private void UpdateMemoriesDisplay()
    {
        if (memoriesText == null)
        {
            Debug.LogError("MainMenuUI: Memories Text is not assigned!");
            return;
        }

        if (saveService == null)
        {
            Debug.LogError("MainMenuUI: SaveService is unavailable!");
            return;
        }

        memoriesText.text =
            "Memories: " + saveService.Data.totalMemories;

        Debug.Log("Memories displayed: " + saveService.Data.totalMemories);
    }

    private void OpenLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    private void ExitGame()
    {
        Debug.Log("Exiting Puzzle World...");
        Application.Quit();
    }
}
