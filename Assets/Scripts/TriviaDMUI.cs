using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TriviaDMUI : MonoBehaviour
{
    private enum UIState
    {
        Setup,
        DifficultySelect,
        ActiveQuestion,
        GameOver
    }

    [Header("Navigation")]
    public string mainMenuSceneName = "MainMenuScene";

    [Header("References")]
    public TriviaManager manager;
    public TriviaAudioController audioController;

    [Header("Setup Panel")]
    public GameObject setupPanel;
    public TMP_InputField team1NameInput;
    public TMP_InputField team2NameInput;
    public Button team1FirstButton;
    public Button team2FirstButton;
    public Button randomFirstButton;
    public TextMeshProUGUI startingTeamLabel;

    [Header("Persistent Header")]
    public GameObject headerBarObject;
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI turnIndicatorText;
    public TextMeshProUGUI team1ScoreText;
    public TextMeshProUGUI team2ScoreText;

    [Header("Gameplay Panels")]
    public GameObject difficultySelectPanel;
    public GameObject scoreOverridePanel;
    public GameObject activeQuestionPanel;
    public GameObject gameOverPanel;

    [Header("Active Question Elements")]
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI timerText;
    public GameObject endTimerEarlyButtonObject;
    public GameObject correctButtonObject;
    public GameObject wrongButtonObject;

    [Header("Reveal Answer Button (Self-Replacing)")]
    public Button revealAnswerButton;
    public TextMeshProUGUI revealAnswerLabel;

    [Header("Game Over")]
    public TextMeshProUGUI gameOverResultText;

    private string currentQuestionAnswer = "";
    private StartingTeamMode selectedStartingMode = StartingTeamMode.Team1;

    private static readonly Color SelectedButtonColor = new Color(0.12f, 0.56f, 0.35f, 1f);
    private static readonly Color UnselectedButtonColor = new Color(0.20f, 0.25f, 0.33f, 1f);

    private void Awake()
    {
        if (manager == null)
            manager = FindAnyObjectByType<TriviaManager>(FindObjectsInactive.Include);

        if (audioController == null)
            audioController = FindAnyObjectByType<TriviaAudioController>(FindObjectsInactive.Include);
    }

    private void Start()
    {
        if (manager == null)
        {
            Debug.LogError("TriviaDMUI: No TriviaManager assigned or found in scene.");
            return;
        }

        manager.OnTurnReady.AddListener(HandleTurnReady);
        manager.OnScoreChanged.AddListener(UpdateHeader);
        manager.OnQuestionStarted.AddListener(HandleQuestionStarted);
        manager.OnTimerTick.AddListener(UpdateTimerDisplay);
        manager.OnTimerExpired.AddListener(HandleTimeUp);
        manager.OnGameOver.AddListener(HandleGameOver);

        selectedStartingMode = manager.startingTeamMode;
        RefreshStartingTeamVisuals();
        ApplyState(UIState.Setup, isTimeUp: false);
    }

    public void SelectTeam1First()
    {
        selectedStartingMode = StartingTeamMode.Team1;
        RefreshStartingTeamVisuals();
    }

    public void SelectTeam2First()
    {
        selectedStartingMode = StartingTeamMode.Team2;
        RefreshStartingTeamVisuals();
    }

    public void SelectRandomFirst()
    {
        selectedStartingMode = StartingTeamMode.Random;
        RefreshStartingTeamVisuals();
    }

    private void RefreshStartingTeamVisuals()
    {
        SetButtonSelected(team1FirstButton, selectedStartingMode == StartingTeamMode.Team1);
        SetButtonSelected(team2FirstButton, selectedStartingMode == StartingTeamMode.Team2);
        SetButtonSelected(randomFirstButton, selectedStartingMode == StartingTeamMode.Random);

        if (startingTeamLabel != null)
        {
            string t1 = GetEnteredTeam1Name();
            string t2 = GetEnteredTeam2Name();

            startingTeamLabel.text = selectedStartingMode switch
            {
                StartingTeamMode.Team1 => $"Starts First: {t1}",
                StartingTeamMode.Team2 => $"Starts First: {t2}",
                _                      => "Starts First: Random"
            };
        }
    }

    private static void SetButtonSelected(Button btn, bool selected)
    {
        if (btn == null || btn.targetGraphic == null) return;
        btn.targetGraphic.color = selected ? SelectedButtonColor : UnselectedButtonColor;
    }

    private string GetEnteredTeam1Name()
    {
        return (team1NameInput != null && !string.IsNullOrWhiteSpace(team1NameInput.text))
            ? team1NameInput.text.Trim()
            : "Team 1";
    }

    private string GetEnteredTeam2Name()
    {
        return (team2NameInput != null && !string.IsNullOrWhiteSpace(team2NameInput.text))
            ? team2NameInput.text.Trim()
            : "Team 2";
    }

    public void ReturnToMainMenu()
    {
        if (audioController != null)
            audioController.StopGameplayTheme();

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void OnStartGameClicked()
    {
        string t1 = team1NameInput != null ? team1NameInput.text : "";
        string t2 = team2NameInput != null ? team2NameInput.text : "";
        manager.StartNewGame(t1, t2, selectedStartingMode);
    }

    public void OnCorrectButtonClicked()
    {
        if (audioController != null)
            audioController.PlayCorrectSound();

        manager.JudgeAnswer(true);
    }

    public void OnWrongButtonClicked()
    {
        if (audioController != null)
            audioController.PlayIncorrectSound();

        manager.JudgeAnswer(false);
    }

    private void HandleTurnReady()
    {
        UpdateHeader();
        ApplyState(UIState.DifficultySelect, isTimeUp: false);

        if (difficultySelectPanel != null)
        {
            Button[] diffButtons = difficultySelectPanel.GetComponentsInChildren<Button>(true);
            foreach (Button btn in diffButtons)
            {
                SetActiveSafe(btn.gameObject, true);
            }
        }
    }

    private void HandleQuestionStarted(TriviaQuestion q)
    {
        currentQuestionAnswer = q.correctAnswer;

        if (questionText != null) questionText.text = q.questionText;
        if (timerText != null) timerText.color = Color.white;

        if (audioController != null)
            audioController.StartGameplayTheme();

        ResetRevealButton();
        ApplyState(UIState.ActiveQuestion, isTimeUp: false);
    }

    private void UpdateTimerDisplay(float timeLeft)
    {
        if (timerText == null) return;
        timerText.text = $"{Mathf.CeilToInt(timeLeft)}s";
        if (timeLeft <= 5f) timerText.color = Color.red;
    }

    private void HandleTimeUp()
    {
        if (timerText != null) timerText.text = "TIME'S UP!";

        if (audioController != null)
            audioController.PlayTimesUpSound();

        ResetRevealButton();
        ApplyState(UIState.ActiveQuestion, isTimeUp: true);
    }

    public void OnRevealAnswerClicked()
    {
        if (revealAnswerButton == null || !revealAnswerButton.interactable) return;

        if (revealAnswerLabel != null)
            revealAnswerLabel.text = currentQuestionAnswer;

        revealAnswerButton.interactable = false;
    }

    private void ResetRevealButton()
    {
        if (revealAnswerLabel != null)
            revealAnswerLabel.text = "Reveal Answer";

        if (revealAnswerButton != null)
            revealAnswerButton.interactable = true;
    }

    private void HandleGameOver(string resultMessage)
    {
        UpdateHeader();

        if (audioController != null)
            audioController.StopGameplayTheme();

        if (gameOverResultText != null) gameOverResultText.text = resultMessage;
        ApplyState(UIState.GameOver, isTimeUp: false);
    }

    private void UpdateHeader()
    {
        string activeTeamName = (manager.currentTeamTurn == 1) ? manager.team1Name : manager.team2Name;

        if (roundText != null) roundText.text = $"Round {manager.currentRound} / {manager.totalRounds}";
        if (turnIndicatorText != null) turnIndicatorText.text = $"{activeTeamName}'s Turn";
        if (team1ScoreText != null) team1ScoreText.text = $"{manager.team1Name}: {manager.team1Score}";
        if (team2ScoreText != null) team2ScoreText.text = $"{manager.team2Name}: {manager.team2Score}";
    }

    private void ApplyState(UIState state, bool isTimeUp)
    {
        bool isSetup = state == UIState.Setup;
        bool isDifficulty = state == UIState.DifficultySelect;
        bool isQuestion = state == UIState.ActiveQuestion;
        bool isGameOver = state == UIState.GameOver;

        SetActiveSafe(setupPanel, isSetup);
        SetActiveSafe(headerBarObject, !isSetup);
        SetActiveSafe(difficultySelectPanel, isDifficulty);
        SetActiveSafe(scoreOverridePanel, isDifficulty);
        SetActiveSafe(activeQuestionPanel, isQuestion);
        SetActiveSafe(gameOverPanel, isGameOver);

        SetActiveSafe(endTimerEarlyButtonObject, isQuestion && !isTimeUp);

        bool postTimerControlsActive = isQuestion && isTimeUp;
        if (revealAnswerButton != null)
            SetActiveSafe(revealAnswerButton.gameObject, postTimerControlsActive);

        SetActiveSafe(correctButtonObject, postTimerControlsActive);
        SetActiveSafe(wrongButtonObject, postTimerControlsActive);
    }

    private static void SetActiveSafe(GameObject obj, bool active)
    {
        if (obj != null && obj.activeSelf != active)
            obj.SetActive(active);
    }
}