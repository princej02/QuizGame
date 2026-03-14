# 🎮 QuizGame

A console-based trivia game built in C# that fetches live questions from the [Open Trivia Database](https://opentdb.com/) API.

## Features

- Fetches real-time trivia questions from OpenTDB
- Multiple categories to play from
- Multiple choice answers (1/2/3/4)
- Score tracking with streak bonuses
- High score leaderboard saved locally
- HTML entity decoding for clean question display

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) or later
- [JetBrains Rider](https://www.jetbrains.com/rider/) (recommended) or any IDE that supports C#

### Running the Project

1. Clone the repository

```bash
git clone https://github.com/your-username/QuizGame.git
cd QuizGame
```

2. Open the solution in Rider and hit the **Run** button, or use the terminal:

```bash
dotnet run
```

## Project Structure

```
QuizGame/
│
├── Models/          # Core domain models (Question, Player, ScoreEntry)
├── Dtos/            # API response shapes (QuestionDto, QuestionResponseDto)
├── Services/        # Business logic (GameService, ScoreService, QuestionApiService, QuestionMapper)
├── Data/            # Persistence (ScoreRepository)
├── UI/              # Console interface (ConsoleUI)
└── Program.cs       # Entry point
```

## API

Questions are fetched from the [Open Trivia Database](https://opentdb.com/api_php) — free, no API key required.

## Future Plans

- [ ] **Category & difficulty selection** — let the player choose a category and difficulty (easy / medium / hard) before each game, using OpenTDB's filter parameters
- [ ] **Countdown timer per question** — each question has a time limit; running out of time counts as a wrong answer

## Built With

- C# / .NET 10
- `System.Net.Http` — HTTP requests
- `System.Text.Json` — JSON deserialisation
- `System.Net.WebUtility` — HTML entity decoding
