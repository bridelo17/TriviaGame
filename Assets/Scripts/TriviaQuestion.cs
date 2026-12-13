using UnityEngine;

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

[CreateAssetMenu(fileName = "NewTriviaQuestion", menuName = "Trivia/Question")]
public class TriviaQuestion : ScriptableObject
{
    [TextArea(3, 6)]
    public string questionText;

    [TextArea(2, 4)]
    public string correctAnswer;

    public Difficulty difficulty;
}