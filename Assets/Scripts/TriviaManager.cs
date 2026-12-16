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
    public float finalRoundTimeLimit = 60f;
    public bool enableFinalRound = true;

    [Header("Live Game State")]
    public string team1Name = "Team 1";
    public string team2Name = "Team 2";
    public StartingTeamMode startingTeamMode = StartingTeamMode.Team1;
    public int currentRound = 1;
    public int currentTeamTurn = 1; // 1 = Team 1, 2 = Team 2
    public int team1Score = 0;
    public int team2Score = 0;

    [Header("Final Round State")]
    public bool isFinalRound = false;
    public int team1Wager = 0;
    public int team2Wager = 0;

    private readonly List<TriviaQuestion> easyPool = new List<TriviaQuestion>();
    private readonly List<TriviaQuestion> mediumPool = new List<TriviaQuestion>();
    private readonly List<TriviaQuestion> hardPool = new List<TriviaQuestion>();
    private readonly HashSet<string> askedQuestionKeys = new HashSet<string>();

    private TriviaQuestion currentQuestion;
    private float timeRemaining;
    private bool isTimerRunning;
    private int teamsPlayedThisRound = 0;

    // Events for the DM UI
    public UnityEvent OnTurnReady;
    public UnityEvent OnScoreChanged;
    public UnityEvent<TriviaQuestion> OnQuestionStarted;
    public UnityEvent<float> OnTimerTick;
    public UnityEvent OnTimerExpired;
    public UnityEvent OnFinalRoundWagerReady;
    public UnityEvent<TriviaQuestion> OnFinalQuestionStarted;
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
        teamsPlayedThisRound = 0;
        currentTeamTurn = ResolveStartingTeam(mode);
        currentQuestion = null;
        isTimerRunning = false;

        isFinalRound = false;
        team1Wager = 0;
        team2Wager = 0;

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
                return Random.Range(1, 3);
        }
    }

    public void InitializePools()
    {
        easyPool.Clear();
        mediumPool.Clear();
        hardPool.Clear();

        if (allQuestions == null) return;

        foreach (var q in allQuestions)
        {
            if (q == null || string.IsNullOrWhiteSpace(q.questionText))
                continue;

            string key = GetQuestionKey(q);
            if (askedQuestionKeys.Contains(key))
                continue;

            switch (q.difficulty)
            {
                case Difficulty.Easy:   easyPool.Add(q); break;
                case Difficulty.Medium: mediumPool.Add(q); break;
                case Difficulty.Hard:   hardPool.Add(q); break;
            }
        }
    }

    public int GetMaxWager(int teamNumber)
    {
        int score = teamNumber == 1 ? team1Score : team2Score;
        return Mathf.Max(0, score);
    }

    public void SelectDifficulty(int difficultyIndex)
    {
        if (isFinalRound) return;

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
            askedQuestionKeys.Add(GetQuestionKey(currentQuestion));

        timeRemaining = questionTimeLimit;
        isTimerRunning = true;

        OnQuestionStarted?.Invoke(currentQuestion);
    }

    public void StartFinalRoundQuestion(int rawTeam1Wager, int rawTeam2Wager)
    {
        team1Wager = Mathf.Clamp(rawTeam1Wager, 0, GetMaxWager(1));
        team2Wager = Mathf.Clamp(rawTeam2Wager, 0, GetMaxWager(2));

        hardPool.RemoveAll(q => q == null || askedQuestionKeys.Contains(GetQuestionKey(q)));

        if (hardPool.Count == 0)
        {
            Debug.LogWarning("No unasked Hard questions left for Final Round! Ending game.");
            EndGame();
            return;
        }

        int rand = Random.Range(0, hardPool.Count);
        currentQuestion = hardPool[rand];
        hardPool.RemoveAt(rand);
        askedQuestionKeys.Add(GetQuestionKey(currentQuestion));

        isFinalRound = true;
        timeRemaining = finalRoundTimeLimit;
        isTimerRunning = true;

        OnFinalQuestionStarted?.Invoke(currentQuestion);
    }

    public void JudgeFinalRound(bool team1Correct, bool team2Correct)
    {
        if (!isFinalRound || currentQuestion == null) return;

        isTimerRunning = false;

        team1Score += team1Correct ? team1Wager : -team1Wager;
        team2Score += team2Correct ? team2Wager : -team2Wager;

        currentQuestion = null;
        OnScoreChanged?.Invoke();
        EndGame();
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
        if (isFinalRound || currentQuestion == null) return;

        isTimerRunning = false;
        int delta = CalculatePoints(currentQuestion.difficulty, isCorrect);

        if (currentTeamTurn == 1) team1Score += delta;
        else team2Score += delta;

        currentQuestion = null;
        teamsPlayedThisRound++;
        AdvanceTurn();
    }

    private void AdvanceTurn()
    {
        if (teamsPlayedThisRound < 2)
        {
            currentTeamTurn = (currentTeamTurn == 1) ? 2 : 1;
            OnTurnReady?.Invoke();
            return;
        }

        teamsPlayedThisRound = 0;

        if (currentRound >= totalRounds)
        {
            if (enableFinalRound && hardPool.Count > 0)
            {
                isFinalRound = true;
                OnFinalRoundWagerReady?.Invoke();
            }
            else
            {
                EndGame();
            }
        }
        else
        {
            currentRound++;
            currentTeamTurn = ResolveStartingTeam(startingTeamMode);
            OnTurnReady?.Invoke();
        }
    }

    private void EndGame()
    {
        isFinalRound = false;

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