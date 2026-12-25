namespace QuizForge;

public sealed class CourseCatalog : ICourseCatalog
{
    private readonly Dictionary<string, CourseDefinition> _courses;

    public CourseCatalog(CourseDefinition[] courses)
    {
        _courses = courses.ToDictionary(course => course.Id);
    }

    public CourseDefinition Get(string courseId)
    {
        return _courses[courseId];
    }
}
