using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum StartingTeamMode
{
    Team1,
    Team2,
    Random
}

public class TriviaManager : MonoBehaviour
{
    [Header("Question Bank")]
    public List<TriviaQuestion> allQuestions = new List<TriviaQuestion>();

    [Header("Game Settings")]
    public int totalRounds = 10;
    public float questionTimeLimit = 20f;

    [Header("Live Game State")]
    public string team1Name = "Team 1";
    public string team2Name = "Team 2";
    public StartingTeamMode startingTeamMode = StartingTeamMode.Team1;
    public int currentRound = 1;
    public int currentTeamTurn = 1; // 1 = Team 1, 2 = Team 2
    public int team1Score = 0;
    public int team2Score = 0;

    private readonly List<TriviaQuestion> easyPool = new List<TriviaQuestion>();
    private readonly List<TriviaQuestion> mediumPool = new List<TriviaQuestion>();
    private readonly List<TriviaQuestion> hardPool = new List<TriviaQuestion>();
    private readonly HashSet<string> askedQuestionKeys = new HashSet<string>();

    private TriviaQuestion currentQuestion;
    private float timeRemaining;
    private bool isTimerRunning;

    // Events for the DM UI
    public UnityEvent OnTurnReady;
    public UnityEvent OnScoreChanged;
    public UnityEvent<TriviaQuestion> OnQuestionStarted;
    public UnityEvent<float> OnTimerTick;
    public UnityEvent OnTimerExpired;
    public UnityEvent<string> OnGameOver;

    private void Awake()
    {
        totalRounds = TriviaGameSettings.TotalRounds;
        questionTimeLimit = TriviaGameSettings.QuestionTimeLimit;
    }

    private void Update()
    {
        if (!isTimerRunning) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            ExpireTimer();
        }
        else
        {
            OnTimerTick?.Invoke(timeRemaining);
        }
    }

    public void SetStartingTeamMode(StartingTeamMode mode)
    {
        startingTeamMode = mode;
    }

    public void StartNewGame(string t1Name, string t2Name)
    {
        StartNewGame(t1Name, t2Name, startingTeamMode);
    }

    public void StartNewGame(string t1Name, string t2Name, StartingTeamMode mode)
    {
        team1Name = string.IsNullOrWhiteSpace(t1Name) ? "Team 1" : t1Name.Trim();
        team2Name = string.IsNullOrWhiteSpace(t2Name) ? "Team 2" : t2Name.Trim();
        startingTeamMode = mode;

        team1Score = 0;
        team2Score = 0;
        currentRound = 1;
        currentTeamTurn = ResolveStartingTeam(mode);
        currentQuestion = null;
        isTimerRunning = false;

        askedQuestionKeys.Clear();
        InitializePools();
        OnTurnReady?.Invoke();
    }

    private int ResolveStartingTeam(StartingTeamMode mode)
    {
        switch (mode)
        {
            case StartingTeamMode.Team1:
                return 1;
            case StartingTeamMode.Team2:
                return 2;
            case StartingTeamMode.Random:
            default:
                return Random.Range(1, 3); // 1 or 2
        }
    }

    public void InitializePools()
    {
        easyPool.Clear();
        mediumPool.Clear();
        hardPool.Clear();

        if (allQuestions == null) return;

        int addedCount = 0;

        foreach (var q in allQuestions)
        {
            if (q == null || string.IsNullOrWhiteSpace(q.questionText))
                continue;

            string key = GetQuestionKey(q);
            if (askedQuestionKeys.Contains(key))
                continue;

            switch (q.difficulty)
            {
                case Difficulty.Easy:
                    easyPool.Add(q);
                    addedCount++;
                    break;
                case Difficulty.Medium:
                    mediumPool.Add(q);
                    addedCount++;
                    break;
                case Difficulty.Hard:
                    hardPool.Add(q);
                    addedCount++;
                    break;
            }
        }

        Debug.Log($"TriviaManager initialized {addedCount} questions -> Easy: {easyPool.Count}, Medium: {mediumPool.Count}, Hard: {hardPool.Count}");
    }

    public void SelectDifficulty(int difficultyIndex)
    {
        Difficulty diff = (Difficulty)difficultyIndex;
        List<TriviaQuestion> pool = GetPool(diff);

        if (pool.Count == 0)
        {
            Debug.LogWarning($"No {diff} questions remaining in active pool!");
            return;
        }

        int rand = Random.Range(0, pool.Count);
        currentQuestion = pool[rand];
        pool.RemoveAt(rand);

        if (currentQuestion != null)
        {
            askedQuestionKeys.Add(GetQuestionKey(currentQuestion));
        }

        timeRemaining = questionTimeLimit;
        isTimerRunning = true;

        OnQuestionStarted?.Invoke(currentQuestion);
    }

    public void ToggleTimerPause()
    {
        if (currentQuestion == null || timeRemaining <= 0f) return;
        isTimerRunning = !isTimerRunning;
    }

    public void EndTimerEarly()
    {
        if (currentQuestion == null) return;
        ExpireTimer();
    }

    private void ExpireTimer()
    {
        timeRemaining = 0f;
        isTimerRunning = false;
        OnTimerTick?.Invoke(0f);
        OnTimerExpired?.Invoke();
    }

    public void Team1PlusOne()  { AdjustTeamScore(1, 1); }
    public void Team1MinusOne() { AdjustTeamScore(1, -1); }
    public void Team2PlusOne()  { AdjustTeamScore(2, 1); }
    public void Team2MinusOne() { AdjustTeamScore(2, -1); }

    public void AdjustTeamScore(int teamNumber, int delta)
    {
        if (teamNumber == 1)
            team1Score += delta;
        else if (teamNumber == 2)
            team2Score += delta;

        OnScoreChanged?.Invoke();
    }

    public void JudgeAnswer(bool isCorrect)
    {
        if (currentQuestion == null) return;

        isTimerRunning = false;
        int delta = CalculatePoints(currentQuestion.difficulty, isCorrect);

        if (currentTeamTurn == 1) team1Score += delta;
        else team2Score += delta;

        currentQuestion = null;
        AdvanceTurn();
    }

    private void AdvanceTurn()
    {
        if (currentTeamTurn == 1)
        {
            currentTeamTurn = 2;
            OnTurnReady?.Invoke();
        }
        else
        {
            if (currentRound >= totalRounds)
            {
                EndGame();
            }
            else
            {
                currentRound++;
                currentTeamTurn = 1;
                OnTurnReady?.Invoke();
            }
        }
    }

    private void EndGame()
    {
        string result;
        if (team1Score > team2Score)
            result = $"{team1Name} Wins! ({team1Score} to {team2Score})";
        else if (team2Score > team1Score)
            result = $"{team2Name} Wins! ({team2Score} to {team1Score})";
        else
            result = $"It's a Tie! ({team1Score} - {team2Score})";

        OnGameOver?.Invoke(result);
    }

    private int CalculatePoints(Difficulty diff, bool isCorrect)
    {
        switch (diff)
        {
            case Difficulty.Easy:   return isCorrect ? 1 : 0;
            case Difficulty.Medium: return isCorrect ? 2 : -1;
            case Difficulty.Hard:   return isCorrect ? 4 : -2;
            default:                return 0;
        }
    }

    private List<TriviaQuestion> GetPool(Difficulty diff)
    {
        switch (diff)
        {
            case Difficulty.Easy:   return easyPool;
            case Difficulty.Medium: return mediumPool;
            case Difficulty.Hard:   return hardPool;
            default:                return easyPool;
        }
    }

    private static string GetQuestionKey(TriviaQuestion q)
    {
        string diffPart = q.difficulty.ToString().ToLowerInvariant();
        string textPart = (q.questionText ?? string.Empty).Trim().ToLowerInvariant();
        return $"{diffPart}|{textPart}";
    }
}