using CertificationService.Data;

namespace CertificationService.Certificates;

public class EfCertificateRepository : ICertificateRepository
{
    private readonly CertificateDbContext _db;

    public EfCertificateRepository(CertificateDbContext db) => _db = db;

    public Certificate Add(Certificate certificate)
    {
        _db.Certificates.Add(certificate);
        _db.SaveChanges();
        return certificate;
    }

    public Certificate? GetById(Guid id) =>
        _db.Certificates.FirstOrDefault(c => c.Id == id);

    public Certificate? Find(Guid studentId, Guid courseId) =>
        _db.Certificates.FirstOrDefault(c => c.StudentId == studentId && c.CourseId == courseId);

    public IReadOnlyList<Certificate> GetByStudent(Guid studentId) =>
        _db.Certificates
            .Where(c => c.StudentId == studentId)
            .OrderByDescending(c => c.IssuedAt)
            .ToList();
}
