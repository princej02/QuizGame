using System.Text.Json.Serialization;

namespace QuizGame.Dtos;

public class QuestionResponseDto
{
    [JsonPropertyName("response_code")]
    public int ResponseCode { get; init; }

    [JsonPropertyName("results")]
    public List<QuestionDto> Questions { get; init; } = new();
}