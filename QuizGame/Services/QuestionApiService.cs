using System.Net.Http.Json;
using QuizGame.Dtos;
using QuizGame.Models;

namespace QuizGame.Services;

public class QuestionApiService
{
    private readonly HttpClient _client;
    
    public  QuestionApiService(HttpClient client)
    {
        _client = client;
    }

    public async Task<List<Question>> GetQuestions()
    {
        try
        {
            const string url = "https://opentdb.com/api.php?amount=10";
            var response = await _client.GetFromJsonAsync<QuestionResponseDto>(url);
            var questions = response!.Questions
            .Select(QuestionMapper.MapToQuestion).ToList();
            return questions;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}