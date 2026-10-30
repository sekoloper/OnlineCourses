namespace CourseService.Grading;

public record EvaluateRequest(string Strategy, List<decimal> Grades);