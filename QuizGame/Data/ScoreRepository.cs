using System.Text.Json;
using QuizGame.Models;

namespace QuizGame.Data;

// reads/write high scores to file
public class ScoreRepository
{
    private readonly string _filePath = "highscores.json";

    public List<ScoreEntry> GetTop10()
    {
        if (!File.Exists(_filePath)) return new List<ScoreEntry>();

        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<ScoreEntry>>(json) ?? new List<ScoreEntry>();
    }

    public void Save(ScoreEntry entry)
    {
        var scores =  GetTop10();
        scores.Add(entry);

        var top10 = scores.OrderByDescending(s => s.Score)
            .Take(10)
            .ToList();
        
        File.WriteAllText(_filePath, JsonSerializer.Serialize(top10));
    }
}