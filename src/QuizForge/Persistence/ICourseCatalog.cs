namespace QuizForge;

public interface ICourseCatalog
{
    CourseDefinition Get(string courseId);
}
