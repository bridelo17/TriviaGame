using UnityEngine;

public static class TriviaGameSettings
{
    private const string RoundsKey = "Trivia_TotalRounds";
    private const string TimeKey = "Trivia_QuestionTimeLimit";

    public static int TotalRounds
    {
        get => PlayerPrefs.GetInt(RoundsKey, 10);
        set
        {
            PlayerPrefs.SetInt(RoundsKey, Mathf.Clamp(value, 1, 50));
            PlayerPrefs.Save();
        }
    }

    public static float QuestionTimeLimit
    {
        get => PlayerPrefs.GetFloat(TimeKey, 20f);
        set
        {
            PlayerPrefs.SetFloat(TimeKey, Mathf.Clamp(value, 5f, 300f));
            PlayerPrefs.Save();
        }
    }
}