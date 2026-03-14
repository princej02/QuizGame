using QuizGame.Models;

namespace QuizGame.UI;

public class ConsoleUi
{
    public void ShowWelcome()
    {
        Console.Clear();
        Console.WriteLine("Welcome to the Quiz Game!");
        Console.WriteLine("Press any key to begin...");
        Console.ReadKey(true);
        Console.WriteLine();
    }

    public string AskPlayerName()
    {
        Console.Write("What is your name? ");
        return Console.ReadLine() ?? "Player1";
    }

    public int ShowMainMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Play Game");
            Console.WriteLine("2. Show High Scores");
            Console.WriteLine("3. Quit Game");
            Console.Write("Choose an option: ");

            var input = Console.ReadLine();

            if (int.TryParse(input, out int selected) && selected >= 1 && selected <= 3)
            {
                return selected;
            }

            SetConsoleColor(ConsoleColor.Red);
            Console.WriteLine("Please enter 1, 2, or 3.");
            ResetConsoleColor();
        }
    }

    public void ShowHighScores(List<ScoreEntry> scores)
    {
        Console.WriteLine();
        Console.WriteLine("High Scores");
        Console.WriteLine("-----------");

        if (scores.Count == 0)
        {
            Console.WriteLine("No scores yet.");
            Console.WriteLine();
            return;
        }

        for (int i = 0; i < scores.Count; i++)
        {
            var score = scores[i];
            Console.WriteLine($"{i + 1}. {score.PlayerName} - {score.Score}");
        }

        Console.WriteLine();
    }

    public string PickCategory(List<string> categories)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Pick a category:");

            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i]}");
            }

            Console.Write("Choose a category: ");
            var input = Console.ReadLine();

            if (int.TryParse(input, out int index) && index >= 1 && index <= categories.Count)
            {
                return categories[index - 1];
            }

            SetConsoleColor(ConsoleColor.Red);
            Console.WriteLine($"Please enter a number between 1 and {categories.Count}.");
            ResetConsoleColor();
        }
    }

    public void ShowQuestion(Question question, Player player)
    {
        Console.WriteLine();
        Console.WriteLine($"{player.Name}, here is your question:");
        Console.WriteLine(question.Text);
        Console.WriteLine();

        for (int i = 0; i < question.Options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {question.Options[i]}");
        }

        Console.WriteLine();
    }

    public int GetAnswer(int optionCount)
    {
        while (true)
        {
            Console.Write("Your answer: ");
            var input = Console.ReadLine();

            if (int.TryParse(input, out int answer) && answer >= 1 && answer <= optionCount)
            {
                return answer - 1;
            }

            SetConsoleColor(ConsoleColor.Red);
            Console.WriteLine($"Please enter a number between 1 and {optionCount}.");
            ResetConsoleColor();
        }
    }

    public void ShowResult(bool correct, Question question, Player player)
    {
        if (correct)
        {
            SetConsoleColor(ConsoleColor.Green);
            Console.WriteLine("Correct!");
        }
        else
        {
            SetConsoleColor(ConsoleColor.Red);
            Console.WriteLine($"Wrong! The correct answer was: {question.Options[question.CorrectIndex]}");
        }

        ResetConsoleColor();
        Console.WriteLine($"{player.Name}'s score: {player.Score}");
    }

    public void ShowFinalScore(Player player, string grade)
    {
        Console.WriteLine();
        Console.WriteLine("Game Over!");
        Console.WriteLine($"{player.Name}, your final score is: {player.Score}");

        SetConsoleColor(GetGradeColor(grade));
        Console.WriteLine(grade);
        ResetConsoleColor();

        Console.WriteLine();
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(true);
        Console.Clear();
    }

    private static void SetConsoleColor(ConsoleColor color)
    {
        Console.ForegroundColor = color;
    }

    private static void ResetConsoleColor()
    {
        Console.ResetColor();
    }

    private static ConsoleColor GetGradeColor(string grade)
    {
        if (grade.StartsWith("S") || grade.StartsWith("A"))
            return ConsoleColor.Green;

        if (grade.StartsWith("B") || grade.StartsWith("C"))
            return ConsoleColor.Yellow;

        return ConsoleColor.Red;
    }
}
