namespace CourseService.Enrollments;

public record EvaluationResult(decimal FinalGrade, int PassingScore, bool Passed, string Status);
