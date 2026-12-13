using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Name")]
    public string gameplaySceneName = "TriviaMainScene";

    [Header("Menu Panels & Title")]
    public GameObject titleObject; // Optional: assign if title sits outside MainMenuPanel
    public GameObject mainMenuPanel;
    public GameObject rulesPanel;
    public GameObject settingsPanel;

    [Header("Settings UI")]
    public TMP_InputField roundsInput;
    public TMP_InputField timeLimitInput;

    private void Start()
    {
        LoadCurrentSettingsIntoUI();
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        SetActiveSafe(titleObject, true);
        SetActiveSafe(mainMenuPanel, true);
        SetActiveSafe(rulesPanel, false);
        SetActiveSafe(settingsPanel, false);
    }

    public void ShowRules()
    {
        SetActiveSafe(titleObject, false);
        SetActiveSafe(mainMenuPanel, false);
        SetActiveSafe(rulesPanel, true);
        SetActiveSafe(settingsPanel, false);
    }

    public void ShowSettings()
    {
        LoadCurrentSettingsIntoUI();
        SetActiveSafe(titleObject, false);
        SetActiveSafe(mainMenuPanel, false);
        SetActiveSafe(rulesPanel, false);
        SetActiveSafe(settingsPanel, true);
    }

    public void SaveSettingsAndBack()
    {
        if (roundsInput != null && int.TryParse(roundsInput.text, out int parsedRounds))
        {
            TriviaGameSettings.TotalRounds = parsedRounds;
        }

        if (timeLimitInput != null && float.TryParse(timeLimitInput.text, out float parsedTime))
        {
            TriviaGameSettings.QuestionTimeLimit = parsedTime;
        }

        LoadCurrentSettingsIntoUI();
        ShowMainMenu();
    }

    public void PlayGame()
    {
        if (roundsInput != null && int.TryParse(roundsInput.text, out int parsedRounds))
            TriviaGameSettings.TotalRounds = parsedRounds;

        if (timeLimitInput != null && float.TryParse(timeLimitInput.text, out float parsedTime))
            TriviaGameSettings.QuestionTimeLimit = parsedTime;

        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void LoadCurrentSettingsIntoUI()
    {
        if (roundsInput != null)
            roundsInput.text = TriviaGameSettings.TotalRounds.ToString();

        if (timeLimitInput != null)
            timeLimitInput.text = TriviaGameSettings.QuestionTimeLimit.ToString("0");
    }

    private static void SetActiveSafe(GameObject obj, bool active)
    {
        if (obj != null && obj.activeSelf != active)
            obj.SetActive(active);
    }
}