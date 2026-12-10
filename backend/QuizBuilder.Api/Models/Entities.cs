namespace QuizBuilder.Api.Models;

public class Branch
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Colaborador"; // AdminCorporativo | GerenteSucursal | Colaborador
    public int BranchId { get; set; }
    public Branch? Branch { get; set; }
}

public class Quiz
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string QuizType { get; set; } = "Survey"; // Survey | Exam
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Question> Questions { get; set; } = new();
}

public class Question
{
    public int Id { get; set; }
    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public List<Option> Options { get; set; } = new();
}

public class Option
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public Question? Question { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
}

public class QuizSubmission
{
    public int Id { get; set; }
    public int QuizId { get; set; }
    public Quiz? Quiz { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public int CorrectAnswers { get; set; }
    public int TotalQuestions { get; set; }
    public List<QuizAnswer> Answers { get; set; } = new();
}

public class QuizAnswer
{
    public int Id { get; set; }
    public int SubmissionId { get; set; }
    public QuizSubmission? Submission { get; set; }
    public int QuestionId { get; set; }
    public int SelectedOptionId { get; set; }
}
