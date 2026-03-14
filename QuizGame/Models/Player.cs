namespace QuizGame.Models;

public class Player
{
    public required string Name { get; set; }
    public int Score { get; set; }
    public int Streak { get; set; }     
    public int CorrectAnswers { get; set; }
    public int TotalAnswers { get; set; }
    
    public double Accuracy => TotalAnswers == 0 ? 0 : (double)CorrectAnswers / TotalAnswers * 100;

}