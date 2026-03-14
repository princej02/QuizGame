using System.Net;
using QuizGame.Dtos;
using QuizGame.Models;

namespace QuizGame.Services;

public static class QuestionMapper
{
    public static Question MapToQuestion(QuestionDto dto)
    {
        var options = dto.IncorrectAnswers
            .Append(dto.CorrectAnswer)
            .Select(WebUtility.HtmlDecode)
            .OrderBy(_ => Random.Shared.Next())
            .ToList();
        
        var correct = WebUtility.HtmlDecode(dto.CorrectAnswer);

        return new Question()
        {
            Type = dto.Type,
            Text = WebUtility.HtmlDecode(dto.Text),
            Category = WebUtility.HtmlDecode(dto.Category),
            Difficulty = dto.Difficulty,
            Options = options!,
            CorrectIndex = options.IndexOf(correct),
            Points = 10
        };
    }
}