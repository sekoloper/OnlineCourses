namespace CourseService.Enrollments;

public record CreateEnrollmentRequest(Guid CourseId, Guid StudentId);