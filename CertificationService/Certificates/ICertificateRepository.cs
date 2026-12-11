namespace CertificationService.Certificates;

public interface ICertificateRepository
{
    Certificate Add(Certificate certificate);
    Certificate? GetById(Guid id);

    // Удостоверение студента по курсу (одно на пару студент и курс)
    Certificate? Find(Guid studentId, Guid courseId);

    IReadOnlyList<Certificate> GetByStudent(Guid studentId);
}
