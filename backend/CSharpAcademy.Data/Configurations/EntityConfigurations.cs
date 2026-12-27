using CSharpAcademy.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CSharpAcademy.Data.Configurations;

public class CourseModuleConfiguration : IEntityTypeConfiguration<CourseModule>
{
    public void Configure(EntityTypeBuilder<CourseModule> builder)
    {
        builder.ToTable("CourseModules");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Title).IsRequired().HasMaxLength(150);
        builder.Property(m => m.Slug).IsRequired().HasMaxLength(150);
        builder.Property(m => m.ModuleCode).IsRequired().HasMaxLength(10);
        builder.Property(m => m.Description).IsRequired().HasMaxLength(1000);
        builder.Property(m => m.IconClass).HasMaxLength(80);
        builder.HasIndex(m => m.Slug).IsUnique();
        builder.HasIndex(m => m.OrderIndex);
    }
}

public class LessonConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("Lessons");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Title).IsRequired().HasMaxLength(200);
        builder.Property(l => l.Slug).IsRequired().HasMaxLength(200);
        builder.Property(l => l.ShortSummary).IsRequired().HasMaxLength(600);
        builder.HasIndex(l => l.Slug).IsUnique();
        builder.HasIndex(l => new { l.ModuleId, l.OrderIndex });

        builder.HasOne(l => l.Module)
            .WithMany(m => m.Lessons)
            .HasForeignKey(l => l.ModuleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class LessonExampleConfiguration : IEntityTypeConfiguration<LessonExample>
{
    public void Configure(EntityTypeBuilder<LessonExample> builder)
    {
        builder.ToTable("LessonExamples");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Category).IsRequired().HasMaxLength(100);
        builder.Property(e => e.Code).IsRequired();
        builder.HasIndex(e => new { e.LessonId, e.OrderIndex });

        builder.HasOne(e => e.Lesson)
            .WithMany(l => l.Examples)
            .HasForeignKey(e => e.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class PracticeExerciseConfiguration : IEntityTypeConfiguration<PracticeExercise>
{
    public void Configure(EntityTypeBuilder<PracticeExercise> builder)
    {
        builder.ToTable("PracticeExercises");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
        builder.Property(e => e.ProblemStatementHinglish).IsRequired();
        builder.Property(e => e.StarterCode).IsRequired();
        builder.HasIndex(e => new { e.LessonId, e.OrderIndex });

        builder.HasOne(e => e.Lesson)
            .WithMany(l => l.Exercises)
            .HasForeignKey(e => e.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class QuizQuestionConfiguration : IEntityTypeConfiguration<QuizQuestion>
{
    public void Configure(EntityTypeBuilder<QuizQuestion> builder)
    {
        builder.ToTable("QuizQuestions");
        builder.HasKey(q => q.Id);
        builder.Property(q => q.QuestionText).IsRequired().HasMaxLength(1000);
        builder.HasIndex(q => new { q.LessonId, q.OrderIndex });

        builder.HasOne(q => q.Lesson)
            .WithMany(l => l.QuizQuestions)
            .HasForeignKey(q => q.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class QuizOptionConfiguration : IEntityTypeConfiguration<QuizOption>
{
    public void Configure(EntityTypeBuilder<QuizOption> builder)
    {
        builder.ToTable("QuizOptions");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.OptionText).IsRequired().HasMaxLength(500);
        builder.HasIndex(o => o.QuizQuestionId);

        builder.HasOne(o => o.QuizQuestion)
            .WithMany(q => q.Options)
            .HasForeignKey(o => o.QuizQuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.FullName).IsRequired().HasMaxLength(150);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(200);
        builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(500);
        builder.Property(u => u.Role).IsRequired().HasMaxLength(50);
        builder.HasIndex(u => u.Email).IsUnique();
    }
}

public class UserProgressConfiguration : IEntityTypeConfiguration<UserProgress>
{
    public void Configure(EntityTypeBuilder<UserProgress> builder)
    {
        builder.ToTable("UserProgress");
        builder.HasKey(p => p.Id);
        builder.HasIndex(p => new { p.UserId, p.LessonId }).IsUnique();

        builder.HasOne(p => p.User)
            .WithMany(u => u.ProgressRecords)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Lesson)
            .WithMany(l => l.UserProgresses)
            .HasForeignKey(p => p.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CodeSubmissionConfiguration : IEntityTypeConfiguration<CodeSubmission>
{
    public void Configure(EntityTypeBuilder<CodeSubmission> builder)
    {
        builder.ToTable("CodeSubmissions");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.SourceCode).IsRequired();
        builder.Property(s => s.ClientIpHash).HasMaxLength(128);
        builder.HasIndex(s => s.CreatedAt);
        builder.HasIndex(s => new { s.UserId, s.LessonId });

        builder.HasOne(s => s.User)
            .WithMany(u => u.CodeSubmissions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class UserQuizAttemptConfiguration : IEntityTypeConfiguration<UserQuizAttempt>
{
    public void Configure(EntityTypeBuilder<UserQuizAttempt> builder)
    {
        builder.ToTable("UserQuizAttempts");
        builder.HasKey(a => a.Id);
        builder.HasIndex(a => new { a.UserId, a.LessonId, a.AttemptedAt });

        builder.HasOne(a => a.User)
            .WithMany(u => u.QuizAttempts)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Lesson)
            .WithMany()
            .HasForeignKey(a => a.LessonId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
