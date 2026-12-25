using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class CourseProgressTests
{
    [Test]
    public void GetRemainingRequiredLessonIds_MixedProgress_ReturnsOnlyIncompleteRequiredLessons()
    {
        var course = CourseExamples.WithOptionalLesson();
        var progress = new CourseProgress(course.Lessons);
        progress.MarkCompleted("lesson-1");

        Assert.That(progress.GetRemainingRequiredLessonIds(),
            Is.EquivalentTo(new[] { "lesson-2", "lesson-3" }));
    }

    [Test]
    public void GetRemainingRequiredLessonIds_AllRequiredLessonsComplete_ReturnsEmpty()
    {
        var course = CourseExamples.WithOptionalLesson();
        var progress = new CourseProgress(course.Lessons);
        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-2");
        progress.MarkCompleted("lesson-3");

        Assert.That(progress.GetRemainingRequiredLessonIds(), Is.Empty);
    }

    [Test]
    public void MarkCompleted_OptionalLesson_CountsTowardsOverallProgress()
    {
        var course = CourseExamples.WithOptionalLesson();
        var progress = new CourseProgress(course.Lessons);

        progress.MarkCompleted("lesson-extra");

        Assert.That(progress.CompletedCount, Is.EqualTo(1));
        Assert.That(progress.TotalCount, Is.EqualTo(4));
    }
    [Test]
    public void MarkCompleted_OptionalLesson_CountsItSeparatelyFromRequiredLessons()
    {
        var course = CourseExamples.WithOptionalLesson();
        var progress = new CourseProgress(course.Lessons);

        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-2");
        progress.MarkCompleted("lesson-extra");

        Assert.That(progress.OptionalCompletedCount, Is.EqualTo(1));
        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(2));
    }
    [Test]
    public void RequiredProgress_OptionalLessonIncomplete_IsThreeOfThree()
    {
        var course = CourseExamples.WithOptionalLesson();
        var progress = new CourseProgress(course.Lessons);

        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-2");
        progress.MarkCompleted("lesson-3");

        Assert.That(progress.RequiredTotalCount, Is.EqualTo(3));
        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(3));
    }

    [Test]
    public void MarkCompleted_KnownLesson_CountsOneOfThree()
    {
        var course = CourseExamples.ReferenceCourse();
        var progress = new CourseProgress(course.Lessons);

        progress.MarkCompleted("lesson-1");

        Assert.That(progress.CompletedCount, Is.EqualTo(1));
        Assert.That(progress.TotalCount, Is.EqualTo(3));
    }

    [Test]
    public void MarkCompleted_UnknownLesson_RejectsWithoutChangingProgress()
    {
        var course = CourseExamples.ReferenceCourse();
        var progress = new CourseProgress(course.Lessons);
        progress.MarkCompleted("lesson-1");

        Assert.That(() => progress.MarkCompleted("unknown"),
                    Throws.ArgumentException);

        Assert.That(progress.CompletedCount, Is.EqualTo(1));
        Assert.That(progress.TotalCount, Is.EqualTo(3));
    }

    [Test]
    public void MarkCompleted_SameLessonTwice_CountsItOnce()
    {
        var course = CourseExamples.ReferenceCourse();
        var progress = new CourseProgress(course.Lessons);

        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-1");

        Assert.That(progress.CompletedCount, Is.EqualTo(1));
    }
}
