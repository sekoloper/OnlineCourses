using System.ComponentModel.DataAnnotations;

namespace CertificationService.Certificates;

public class IssueCertificateRequest
{
    public Guid StudentId { get; set; }
    public Guid CourseId { get; set; }

    [Required, MaxLength(200)]
    public string CourseTitle { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "100")]
    public decimal FinalGrade { get; set; }
}

public record CertificateResponse(
    Guid Id,
    Guid StudentId,
    string StudentName,
    Guid CourseId,
    string CourseTitle,
    decimal FinalGrade,
    DateTime IssuedAt);
