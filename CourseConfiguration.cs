using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_03
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.Description)
                   .HasMaxLength(1000);

            builder.Property(c => c.Price)
                   .IsRequired()
                   .HasPrecision(10, 2);

            builder.Property(c => c.Level)
                   .IsRequired();

            builder.Property(c => c.IsPublished)
                   .IsRequired();

            builder.Property(c => c.PublishedAt)
                   .IsRequired(false);

            builder.HasOne(c => c.Instructor)
                   .WithMany(i => i.Courses)
                   .HasForeignKey(c => c.InstructorId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Category)
                   .WithMany(cat => cat.Courses)
                   .HasForeignKey(c => c.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Course
                {
                    Id = 1,
                    Title = "C# Fundamentals",
                    Description = "Core C# and OOP",
                    Price = 500m,
                    Level = CourseLevel.Beginner,
                    IsPublished = true,
                    PublishedAt = new DateTime(2025, 1, 15),
                    InstructorId = 1,
                    CategoryId = 1
                },
                new Course
                {
                    Id = 2,
                    Title = "EF Core",
                    Description = "Relationships, LINQ",
                    Price = 1200m,
                    Level = CourseLevel.Intermediate,
                    IsPublished = true,
                    PublishedAt = new DateTime(2025, 2, 10),
                    InstructorId = 1,
                    CategoryId = 3
                },
                new Course
                {
                    Id = 3,
                    Title = "ASP.NET Core Web API",
                    Description = "Building RESTful APIs",
                    Price = 1500m,
                    Level = CourseLevel.Intermediate,
                    IsPublished = true,
                    PublishedAt = new DateTime(2025, 3, 5),
                    InstructorId = 2,
                    CategoryId = 3
                },
                new Course
                {
                    Id = 4,
                    Title = "SQL Server",
                    Description = "Indexing & query tuning",
                    Price = 1800m,
                    Level = CourseLevel.Advanced,
                    IsPublished = true,
                    PublishedAt = new DateTime(2025, 4, 1),
                    InstructorId = 2,
                    CategoryId = 5
                },
                new Course
                {
                    Id = 5,
                    Title = "Modern UI Basics",
                    Description = "Draft course for UI fundamentals",
                    Price = 700m,
                    Level = CourseLevel.Beginner,
                    IsPublished = false,
                    PublishedAt = null,
                    InstructorId = 3,
                    CategoryId = 4
                },
                new Course
                {
                    Id = 6,
                    Title = "Distributed Systems Architecture",
                    Description = "Upcoming advanced course",
                    Price = 2500m,
                    Level = CourseLevel.Advanced,
                    IsPublished = false,
                    PublishedAt = null,
                    InstructorId = 3,
                    CategoryId = 2
                }
            );
        }
    }
}
