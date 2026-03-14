using QuizGame.Data;
using QuizGame.Services;
using QuizGame.UI;

var httpClient = new HttpClient();
var questionApiService = new QuestionApiService(httpClient);
var scoreService = new ScoreService();
var scoreRepository = new ScoreRepository();
var ui = new ConsoleUi();

var game = new GameService(ui, scoreService, scoreRepository, questionApiService);

await game.RunAsync();