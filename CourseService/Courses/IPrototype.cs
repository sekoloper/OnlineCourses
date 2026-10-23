namespace CourseService.Courses;

public interface IPrototype<T>
{
    T Clone();
}