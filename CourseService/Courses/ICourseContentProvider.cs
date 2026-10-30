namespace CourseService.Courses;

public interface ICourseContentProvider
{
    IReadOnlyList<Material> GetMaterials(Guid courseId, Guid studentId);
}