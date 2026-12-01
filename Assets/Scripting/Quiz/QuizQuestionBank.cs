
using UnityEngine;

[System.Serializable]
public class QuizQuestion
{
    [TextArea(2, 5)]
    public string question;

    [Header("Answer Options")]
    public string answerA;
    public string answerB;

    [Range(0, 1)]
    public int correctAnswerIndex;

    [TextArea(2, 4)]
    public string explanation;
}

[CreateAssetMenu(
    fileName = "NewQuestionBank",
    menuName = "404 Health Not Found/Question Bank"
)]
public class QuizQuestionBank : ScriptableObject
{
    [Header("Question Bank")]
    public string levelName;

    public QuizQuestion[] questions;
}
