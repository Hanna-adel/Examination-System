# 🎓 Examination System

A full-stack web application built with **Blazor Server** and **ASP.NET Core**, where admins can manage exams and students can take tests and review their results.

## ✨ Features

### 👨‍💼 Admin Dashboard
- Add and manage **Subjects**
- Create **Tests** with title, description, duration, and passing score
- Add **Questions** with multiple choice **Options**
- Mark the correct answer for each question

### 👨‍🎓 Student Panel
- Browse available tests by subject
- Take timed exams
- View result immediately after finishing:
  - ✅ Correct answers highlighted
  - ❌ Wrong answers shown with the correct answer
  - Final score and pass/fail status

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | Blazor Server |
| Backend | ASP.NET Core (.NET 10) |
| Database | MS SQL Server |
| ORM | Entity Framework Core |
| Auth | ASP.NET Core Identity |
| Hosting | SOMEE.com |

## 📦 Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server or SQL Server Express
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
```bash
   git clone https://github.com/hanna-adel/Examination-System.git
   cd Examination-System
```

2. Update the connection string in `appsettings.json`
```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=examsys;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
   }
```

3. Apply database migrations
```bash
   dotnet ef database update
```

4. Run the project
```bash
   dotnet run
```

5. Open your browser and navigate to `https://localhost:5001`

## 🗄️ Database Schema

- **Subjects** — exam categories
- **Tests** — belong to a subject, have duration & passing score
- **Questions** — belong to a test
- **Options** — multiple choice answers per question (one marked correct)
- **StudentExams** — records each student's exam attempt
- **StudentAnswers** — stores each answer with correct/incorrect flag

## 🌐 Live Demo

[examsys.somee.com](http://examsys.somee.com)

## 📁 Project Structure
```
Examination-System/
├── Components/        # Blazor components & pages
│   ├── Admin/         # Admin dashboard pages
│   └── Student/       # Student exam pages
├── Models/            # Entity models
├── Data/              # DbContext and migrations
├── Services/          # Business logic
├── wwwroot/           # Static files (CSS, JS)
└── appsettings.json   # Configuration
```

## 📄 License

This project is for educational purposes.

## 👩‍💻 Author

**Hanna Adel** — [github.com/hanna-adel](https://github.com/hanna-adel)
