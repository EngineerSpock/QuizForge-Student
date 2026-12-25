using QuizForge;

namespace QuizForge.Tests;

public static class CourseExamples
{
    public static CourseDefinition WithOptionalLesson()
    {
        var course = ReferenceCourse();
        return new CourseDefinition(
            course.Id,
            course.FinalQuiz,
            course.Lessons
                .Append(new Lesson("lesson-extra", isRequired: false))
                .ToArray());
    }

    public static CourseDefinition ReferenceCourse()
    {
        return new CourseDefinition(
            "course-testing", QuizExamples.ReferenceQuiz(),
            new[]
            {
                new Lesson("lesson-1", isRequired: true),
                new Lesson("lesson-2", isRequired: true),
                new Lesson("lesson-3", isRequired: true)
            });
    }
}
