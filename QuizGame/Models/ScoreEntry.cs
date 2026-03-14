namespace QuizGame.Models;

public class ScoreEntry
{
    public required string PlayerName { get; set; }
    public int Score { get; set; }
    public DateTime Date { get; set; }
}