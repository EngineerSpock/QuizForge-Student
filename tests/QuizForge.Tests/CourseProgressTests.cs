using NUnit.Framework;
using QuizForge;

namespace QuizForge.Tests;

public class CourseProgressTests
{
    [Test]
    public void GetCompletedLessonIds_ReturnsIndependentSnapshotIncludingOptionalLessons()
    {
        var progress = new CourseProgress(CourseExamples.WithOptionalLesson().Lessons);
        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-extra");

        var snapshot = progress.GetCompletedLessonIds();
        Assert.That(snapshot, Is.EquivalentTo(new[] { "lesson-1", "lesson-extra" }));
        Array.Fill(snapshot, "foreign");
        progress.MarkCompleted("lesson-2");

        Assert.That(progress.GetCompletedLessonIds(),
                    Is.EquivalentTo(new[] { "lesson-1", "lesson-2", "lesson-extra" }));
        Assert.That(snapshot, Is.All.EqualTo("foreign"));
    }

    [Test]
    public void MarkCompleted_RequiredLesson_CountsOneOfThree()
    {
        var progress = new CourseProgress(CourseExamples.ReferenceCourse().Lessons);

        progress.MarkCompleted("lesson-1");

        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(1));
        Assert.That(progress.RequiredTotalCount, Is.EqualTo(3));
    }

    [Test]
    public void MarkCompleted_SameLessonTwice_CountsItOnce()
    {
        var progress = new CourseProgress(CourseExamples.ReferenceCourse().Lessons);

        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-1");

        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(1));
    }

    [Test]
    public void MarkCompleted_UnknownLesson_RejectsWithoutChangingProgress()
    {
        var progress = new CourseProgress(CourseExamples.WithOptionalLesson().Lessons);
        progress.MarkCompleted("lesson-1");

        Assert.That(() => progress.MarkCompleted("foreign"), Throws.ArgumentException);

        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(1));
        Assert.That(progress.OptionalCompletedCount, Is.Zero);
        Assert.That(progress.GetRemainingRequiredLessonIds(),
                    Is.EquivalentTo(new[] { "lesson-2", "lesson-3" }));
    }

    [Test]
    public void RequiredProgress_OptionalLessonIncomplete_AllRequiredCanBeComplete()
    {
        var progress = new CourseProgress(CourseExamples.WithOptionalLesson().Lessons);

        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-2");
        progress.MarkCompleted("lesson-3");

        Assert.That(progress.RequiredTotalCount, Is.EqualTo(3));
        Assert.That(progress.RequiredCompletedCount, Is.EqualTo(3));
        Assert.That(progress.OptionalCompletedCount, Is.Zero);
    }

    [Test]
    public void MarkCompleted_OptionalLessonTwice_OnlyCountsOptionalOnce()
    {
        var progress = new CourseProgress(CourseExamples.WithOptionalLesson().Lessons);

        progress.MarkCompleted("lesson-extra");
        progress.MarkCompleted("lesson-extra");

        Assert.That(progress.RequiredCompletedCount, Is.Zero);
        Assert.That(progress.RequiredTotalCount, Is.EqualTo(3));
        Assert.That(progress.OptionalCompletedCount, Is.EqualTo(1));
    }

    [Test]
    public void GetRemainingRequiredLessonIds_MixedProgress_ExcludesCompletedAndOptional()
    {
        var progress = new CourseProgress(CourseExamples.WithOptionalLesson().Lessons);
        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-extra");

        var remaining = progress.GetRemainingRequiredLessonIds();

        Assert.That(remaining, Is.EquivalentTo(new[] { "lesson-2", "lesson-3" }));
    }

    [Test]
    public void GetRemainingRequiredLessonIds_AllRequiredComplete_ReturnsEmpty()
    {
        var progress = new CourseProgress(CourseExamples.WithOptionalLesson().Lessons);
        progress.MarkCompleted("lesson-1");
        progress.MarkCompleted("lesson-2");
        progress.MarkCompleted("lesson-3");

        Assert.That(progress.GetRemainingRequiredLessonIds(), Is.Empty);
    }
}
