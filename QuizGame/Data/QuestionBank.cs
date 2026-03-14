using QuizGame.Models;

namespace QuizGame.Data;

// stores all questions
public static class QuestionBank
{
    public static List<Question> GetAll() => new List<Question>
    {
        new Question
    {
        Text = "What is the capital of France?",
        Options = new List<string> { "Berlin", "Madrid", "Paris", "Rome" },
        CorrectIndex = 2,
        Points = 10,
        Category = "Geography"
    },
    new Question
    {
        Text = "Which planet is known as the Red Planet?",
        Options = new List<string> { "Earth", "Mars", "Jupiter", "Saturn" },
        CorrectIndex = 1,
        Points = 10,
        Category = "Science"
    },
    new Question
    {
        Text = "Who wrote 'Romeo and Juliet'?",
        Options = new List<string> { "Charles Dickens", "William Shakespeare", "Jane Austen", "Mark Twain" },
        CorrectIndex = 1,
        Points = 10,
        Category = "Literature"
    },
    new Question
    {
        Text = "What is the largest ocean on Earth?",
        Options = new List<string> { "Atlantic Ocean", "Indian Ocean", "Pacific Ocean", "Arctic Ocean" },
        CorrectIndex = 2,
        Points = 10,
        Category = "Geography"
    },
    new Question
    {
        Text = "Which language is primarily used for Android development?",
        Options = new List<string> { "Swift", "Kotlin", "Go", "Rust" },
        CorrectIndex = 1,
        Points = 10,
        Category = "Technology"
    },
    new Question
    {
        Text = "What does CPU stand for?",
        Options = new List<string> { "Central Processing Unit", "Computer Personal Unit", "Central Program Utility", "Control Processing Unit" },
        CorrectIndex = 0,
        Points = 10,
        Category = "Technology"
    },
    new Question
    {
        Text = "Who developed the theory of relativity?",
        Options = new List<string> { "Isaac Newton", "Nikola Tesla", "Albert Einstein", "Galileo Galilei" },
        CorrectIndex = 2,
        Points = 10,
        Category = "Science"
    },
    new Question
    {
        Text = "Which country hosted the 2016 Summer Olympics?",
        Options = new List<string> { "China", "Brazil", "UK", "Japan" },
        CorrectIndex = 1,
        Points = 10,
        Category = "Sports"
    },
    new Question
    {
        Text = "What year did the World Wide Web become publicly available?",
        Options = new List<string> { "1985", "1991", "1998", "2003" },
        CorrectIndex = 1,
        Points = 15,
        Category = "Technology"
    },
    new Question
    {
        Text = "Which element has the chemical symbol 'O'?",
        Options = new List<string> { "Gold", "Oxygen", "Osmium", "Iron" },
        CorrectIndex = 1,
        Points = 5,
        Category = "Science"
    }
    };
    
    public static List<string> GetCategories() => 
        GetAll().Select(x => x.Category).Distinct().ToList();
    
    public static List<Question> GetByCategory(string category) =>
        GetAll().Where(x => x.Category == category).ToList();
}