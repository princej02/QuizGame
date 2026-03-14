namespace QuizGame.Models;

public class QuestionResponse
{
    public int ResponseCode { get; init; }

    public List<Question> Questions { get; init; } = new();
}