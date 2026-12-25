using QuizForge;

namespace QuizForge.Tests;

public static class CourseExamples
{
    public static CourseDefinition ReferenceCourse()
    {
        return new CourseDefinition("course-testing", QuizExamples.ReferenceQuiz());
    }
}
