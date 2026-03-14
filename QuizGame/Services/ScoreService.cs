using QuizGame.Models;

namespace QuizGame.Services;

public class ScoreService
{
    // score calculation, streaks
    private const int StreakBonus = 5;

    public bool ProcessAnswer(Player player, Question question, int answerIndex)
    {
        player.TotalAnswers++;
        bool correct = answerIndex == question.CorrectIndex;

        if (correct)
        {
            player.CorrectAnswers++;
            player.Streak++;
            int bonus = player.Streak >= 3 ? StreakBonus : 0;
            player.Score += question.Points + bonus;
        }
        else
        {
            player.Streak = 0;
        }
        
        return correct;
    }

    public string GetGrade(Player player) => player.Accuracy switch
    {
        >= 90 => "S - Legendary!",
        >= 75 => "A — Excellent!",
        >= 60 => "B — Good job!",
        >= 40 => "C — Not bad.",
        _ => "D — Keep practicing!"
    };
}