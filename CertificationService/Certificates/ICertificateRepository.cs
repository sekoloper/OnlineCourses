namespace CertificationService.Certificates;

public interface ICertificateRepository
{
    Certificate Add(Certificate certificate);
    Certificate? GetById(Guid id);

    Certificate? Find(Guid studentId, Guid courseId);

    IReadOnlyList<Certificate> GetByStudent(Guid studentId);
}
