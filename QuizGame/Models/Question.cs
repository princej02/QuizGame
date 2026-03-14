using System.Text.Json.Serialization;

namespace QuizGame.Models;

public class Question
{
    public string Type { get; set; } = "";
    public string Text { get; set; } = "";
    public string Difficulty { get; set; } = "";
    public string Category { get; set; } = "";

    public List<string> Options { get; set; } = new();

    public int CorrectIndex { get; init; }

    public int Points { get; init; }
}
