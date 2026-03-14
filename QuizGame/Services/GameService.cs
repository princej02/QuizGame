using QuizGame.Data;
using QuizGame.Models;
using QuizGame.UI;

namespace QuizGame.Services;

// core game loop logic
public class GameService
{
    private readonly ConsoleUi _ui;
    private readonly ScoreService _scoreService;
    private readonly ScoreRepository _scoreRepo;
    private readonly QuestionApiService _questionApiService;

    public GameService(
        ConsoleUi ui, 
        ScoreService scoreService, 
        ScoreRepository scoreRepo,
        QuestionApiService questionApiService
    )
    {
        _ui = ui;
        _scoreService = scoreService;
        _scoreRepo = scoreRepo;
        _questionApiService = questionApiService;
    }

    public async Task RunAsync()
    {
        _ui.ShowWelcome();
        string name = _ui.AskPlayerName();
        var player = new Player { Name = name };

        bool playing = true;
        while (playing)
        {
            switch (_ui.ShowMainMenu())
            {
                case 1: await PlayGameAsync(player); break;
                case 2: _ui.ShowHighScores(_scoreRepo.GetTop10());  break;
                case 3: playing = false; break;
            }
        }
    }

    private async Task PlayGameAsync(Player player)
    {
        // var categories = QuestionBank.GetCategories();
        // string category = _ui.PickCategory(categories);

        var questions = await _questionApiService.GetQuestions();

        foreach (var question in questions)
        {
            _ui.ShowQuestion(question, player);
            var answer = _ui.GetAnswer(question.Options.Count);
            var correct = _scoreService.ProcessAnswer(player, question, answer);
            _ui.ShowResult(correct, question, player);
        }

        var grade = _scoreService.GetGrade(player);
        _ui.ShowFinalScore(player, grade);
        _scoreRepo.Save(new ScoreEntry
        {
            PlayerName = player.Name,
            Score = player.Score,
            Date = DateTime.Now
        });
    }
}