using Microsoft.EntityFrameworkCore;

namespace EF_Assignment_03
{
    internal class Program
    {
        static void Main()
        {

            using var context = new AppDbContext();
            
            SeedStudentsAndEnrollments(context);

            Console.WriteLine("\n=== 1. CREATE OPERATIONS ===");
            AddInstructor(context, "Sara Mostafa", "sara.mostafa@platform.edu", "Cloud & DevOps mentor");

            AddCourse(context, "EF Core Deep Dive", "Advanced EF Core internals", 1400m, CourseLevel.Intermediate, true, instructorId: 1, categoryId: 3);
            AddCourse(context, "Invalid Course", "Missing FK test", 500m, CourseLevel.Beginner, false, instructorId: 999, categoryId: 1);

            AddThreeStudents(context);

            EnrollStudent(context, studentId: 1, courseId: 3);
            EnrollStudent(context, studentId: 1, courseId: 5);
            EnrollStudent(context, studentId: 1, courseId: 1);

            Console.WriteLine("\n=== 2. READ OPERATIONS ===");
            FindCourseByIdAndTitle(context, courseId: 2, title: "EF Core Mastery");
            FindCourseByIdAndTitle(context, courseId: 999, title: "Non-Existent Course");

            FilterCoursesByPriceRange(context, minPrice: 600m, maxPrice: 1800m);

            PrintSubCategoriesAndTopLevel(context, parentCategoryId: 1);

            PrintCourseRosterWithoutJoins(context, courseId: 1);

            Console.WriteLine("\n=== 3. UPDATE OPERATIONS ===");
            ChangeCoursePrice(context, courseId: 1, newPrice: 550m);

            UpdateEnrollmentProgress(context, studentId: 1, courseId: 2, newProgress: 100, finalGrade: 95.5m);
            UpdateEnrollmentProgress(context, studentId: 1, courseId: 1, newProgress: 150, finalGrade: null);

            PublishCourse(context, courseId: 5);

            Console.WriteLine("\n=== 4. DELETE & BULK OPERATIONS ===");
            UnenrollStudent(context, studentId: 2, courseId: 2);

            TryDeleteCategoryWithSubCategories(context, categoryId: 1);
            SafeDeleteCategory(context, categoryId: 4);

            DeleteCourseAndCheckEnrollments(context, courseId: 3);

            BulkRaisePublishedCoursePrices(context, level: CourseLevel.Intermediate);

            BulkDeleteDroppedEnrollments(context);
        }

        static void SeedStudentsAndEnrollments(AppDbContext context)
        {
            if (!context.Students.Any())
            {
                var students = new List<Student>
            {
                new() { FullName = "Youssef Ibrahim", Email = "youssef@student.edu", DateOfBirth = new DateTime(2002, 5, 12) },
                new() { FullName = "Nourhan Samir", Email = "nourhan@student.edu", DateOfBirth = new DateTime(2003, 8, 22) },
                new() { FullName = "Karim Tarek", Email = "karim@student.edu", DateOfBirth = new DateTime(2001, 11, 3) },
                new() { FullName = "Salma Hany", Email = "salma@student.edu", DateOfBirth = new DateTime(2004, 2, 18) },
                new() { FullName = "Mahmoud Ali", Email = "mahmoud@student.edu", DateOfBirth = new DateTime(2002, 9, 30) }
            };

                context.Students.AddRange(students);
                context.SaveChanges();
                
            }

            if (!context.Enrollments.Any())
            {
                var enrollments = new List<Enrollment>
            {
                new() { StudentId = 1, CourseId = 1, EnrolledAt = DateTime.Now.AddDays(-30), Progress = 60, Status = EnrollmentStatus.Active, FinalGrade = null },
                new() { StudentId = 1, CourseId = 2, EnrolledAt = DateTime.Now.AddDays(-25), Progress = 45, Status = EnrollmentStatus.Active, FinalGrade = null },
                new() { StudentId = 2, CourseId = 1, EnrolledAt = DateTime.Now.AddDays(-40), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 92.2m },
                new() { StudentId = 2, CourseId = 2, EnrolledAt = DateTime.Now.AddDays(-20), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 88.5m },
                new() { StudentId = 3, CourseId = 2, EnrolledAt = DateTime.Now.AddDays(-15), Progress = 25, Status = EnrollmentStatus.Dropped, FinalGrade = null },
                new() { StudentId = 3, CourseId = 3, EnrolledAt = DateTime.Now.AddDays(-10), Progress = 30, Status = EnrollmentStatus.Active, FinalGrade = null },
                new() { StudentId = 4, CourseId = 3, EnrolledAt = DateTime.Now.AddDays(-35), Progress = 100, Status = EnrollmentStatus.Completed, FinalGrade = 96.0m },
                new() { StudentId = 5, CourseId = 4, EnrolledAt = DateTime.Now.AddDays(-12), Progress = 15, Status = EnrollmentStatus.Dropped, FinalGrade = null }
            };

                context.Enrollments.AddRange(enrollments);
                context.SaveChanges();
            }
        }

        static void AddInstructor(AppDbContext context, string fullName, string email, string? bio)
        {
            var instructor = new Instructor
            {
                FullName = fullName,
                Email = email,
                Bio = bio,
                JoinedAt = DateTime.UtcNow
            };

            context.Instructors.Add(instructor);
            context.SaveChanges();
            Console.WriteLine($"Added Instructor '{instructor.FullName}' with Id = {instructor.Id}");
        }

        static void AddCourse(
            AppDbContext context,
            string title,
            string? description,
            decimal price,
            CourseLevel level,
            bool isPublished,
            int instructorId,
            int categoryId)
        {
            bool instructorExists = context.Instructors.Any(i => i.Id == instructorId);
            bool categoryExists = context.Categories.Any(c => c.Id == categoryId);

            if (!instructorExists || !categoryExists)
            {
                Console.WriteLine($"Cannot add course '{title}': Instructor ({instructorId}) or Category ({categoryId}) does not exist.");
                return;
            }

            var course = new Course
            {
                Title = title,
                Description = description,
                Price = price,
                Level = level,
                IsPublished = isPublished,
                PublishedAt = isPublished ? DateTime.UtcNow : null,
                InstructorId = instructorId,
                CategoryId = categoryId
            };

            context.Courses.Add(course);
            context.SaveChanges();
            Console.WriteLine($"Added Course '{course.Title}' with Id = {course.Id}");
        }

        static void AddThreeStudents(AppDbContext context)
        {
            var newStudents = new List<Student>
        {
            new() { FullName = "Ziad Nabil", Email = "ziad@student.edu", DateOfBirth = new DateTime(2003, 4, 14) },
            new() { FullName = "Mariam Ashraf", Email = "mariam@student.edu", DateOfBirth = new DateTime(2002, 7, 9) },
            new() { FullName = "Hossam Adel", Email = "hossam@student.edu", DateOfBirth = new DateTime(2004, 1, 25) }
        };

            context.Students.AddRange(newStudents);
            context.SaveChanges();

            var ids = string.Join(", ", newStudents.Select(s => s.Id));
            Console.WriteLine($"Added 3 students with generated Ids: {ids}");
        }

        static void EnrollStudent(AppDbContext context, int studentId, int courseId)
        {
            bool studentExists = context.Students.Any(s => s.Id == studentId);
            if (!studentExists)
            {
                Console.WriteLine($"Enrollment refused: Student with Id {studentId} was not found.");
                return;
            }

            var courseInfo = context.Courses
                .AsNoTracking()
                .Where(c => c.Id == courseId)
                .Select(c => new { c.Id, c.Title, c.IsPublished })
                .FirstOrDefault();

            if (courseInfo is null)
            {
                Console.WriteLine($"Enrollment refused: Course with Id {courseId} was not found.");
                return;
            }

            if (!courseInfo.IsPublished)
            {
                Console.WriteLine($"Enrollment refused: Course '{courseInfo.Title}' is not published yet.");
                return;
            }

            bool alreadyEnrolled = context.Enrollments.Any(e => e.StudentId == studentId && e.CourseId == courseId);
            if (alreadyEnrolled)
            {
                Console.WriteLine($"Enrollment refused: Student {studentId} is already enrolled in '{courseInfo.Title}'.");
                return;
            }

            context.Enrollments.Add(new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledAt = DateTime.UtcNow,
                Progress = 0,
                Status = EnrollmentStatus.Active,
                FinalGrade = null
            });

            context.SaveChanges();
            Console.WriteLine($"Student {studentId} enrolled successfully in '{courseInfo.Title}'.");
        }

        static void FindCourseByIdAndTitle(AppDbContext context, int courseId, string title)
        {
            var byId = context.Courses.Find(courseId);
            Console.WriteLine(byId is not null
                ? $"Find by Id ({courseId}): {byId.Title} - {byId.Price:C}"
                : $"Find by Id ({courseId}): not found");

            var byTitle = context.Courses.FirstOrDefault(c => c.Title == title);
            Console.WriteLine(byTitle is not null
                ? $"FirstOrDefault by Title ('{title}'): Id={byTitle.Id}, Price={byTitle.Price:C}"
                : $"FirstOrDefault by Title ('{title}'): not found");
        }

        static void FilterCoursesByPriceRange(AppDbContext context, decimal minPrice, decimal maxPrice)
        {
            if (minPrice > maxPrice)
            {
                Console.WriteLine("Invalid price filter: minPrice cannot be greater than maxPrice.");
                return;
            }

            var courses = context.Courses
                .AsNoTracking()
                .Where(c => c.Price >= minPrice && c.Price <= maxPrice)
                .OrderByDescending(c => c.Price)
                .Select(c => new { c.Title, c.Level, c.Price })
                .ToList();

            Console.WriteLine($"Courses priced between {minPrice:C} and {maxPrice:C}:");
            foreach (var c in courses)
            {
                Console.WriteLine($" - {c.Title} | Level: {c.Level} | Price: {c.Price:C}");
            }
        }

        static void PrintSubCategoriesAndTopLevel(AppDbContext context, int parentCategoryId)
        {
            var directSubs = context.Categories
                .AsNoTracking()
                .Where(c => c.ParentCategoryId == parentCategoryId)
                .Select(c => new { c.Id, c.Name })
                .ToList();

            Console.WriteLine($"Direct sub-categories of Category Id {parentCategoryId}:");
            if (directSubs.Count == 0)
                Console.WriteLine(" - None found");
            else
                foreach (var sub in directSubs)
                    Console.WriteLine($" - [{sub.Id}] {sub.Name}");

            var topLevel = context.Categories
                .AsNoTracking()
                .Where(c => c.ParentCategoryId == null)
                .Select(c => new { c.Id, c.Name })
                .ToList();

            Console.WriteLine("Top-level categories:");
            foreach (var top in topLevel)
                Console.WriteLine($" - [{top.Id}] {top.Name}");
        }

        static void PrintCourseRosterWithoutJoins(AppDbContext context, int courseId)
        {
            bool courseExists = context.Courses.Any(c => c.Id == courseId);
            if (!courseExists)
            {
                Console.WriteLine($"Course with Id {courseId} not found.");
                return;
            }

            var studentIds = context.Enrollments
                .AsNoTracking()
                .Where(e => e.CourseId == courseId)
                .Select(e => e.StudentId)
                .ToList();

            var studentNames = context.Students
                .AsNoTracking()
                .Where(s => studentIds.Contains(s.Id))
                .Select(s => s.FullName)
                .ToList();

            Console.WriteLine($"Course Id {courseId} enrolled students count: {studentNames.Count}");
            foreach (var name in studentNames)
            {
                Console.WriteLine($" - {name}");
            }
        }

        static void ChangeCoursePrice(AppDbContext context, int courseId, decimal newPrice)
        {
            if (newPrice < 0)
            {
                Console.WriteLine("Invalid price: price cannot be negative.");
                return;
            }

            var course = context.Courses.FirstOrDefault(c => c.Id == courseId);
            if (course is null)
            {
                Console.WriteLine($"Course with Id {courseId} not found.");
                return;
            }

            course.Price = newPrice;
            context.SaveChanges();
            Console.WriteLine($"Updated price of '{course.Title}' to {course.Price:C}.");
        }

        static void UpdateEnrollmentProgress(AppDbContext context, int studentId, int courseId, int newProgress, decimal? finalGrade)
        {
            if (newProgress < 0 || newProgress > 100)
            {
                Console.WriteLine($"Rejected progress ({newProgress}): must be between 0 and 100.");
                return;
            }

            var enrollment = context.Enrollments.Find(studentId, courseId);
            if (enrollment is null)
            {
                Console.WriteLine($"Enrollment for Student {studentId} in Course {courseId} not found.");
                return;
            }

            enrollment.Progress = newProgress;
            if (newProgress == 100)
            {
                enrollment.Status = EnrollmentStatus.Completed;
                if (finalGrade.HasValue)
                    enrollment.FinalGrade = finalGrade.Value;
            }

            context.SaveChanges();
            Console.WriteLine($"Updated enrollment (Student={studentId}, Course={courseId}) -> Progress={enrollment.Progress}%, Status={enrollment.Status}.");
        }

        static void PublishCourse(AppDbContext context, int courseId)
        {
            var course = context.Courses.FirstOrDefault(c => c.Id == courseId);
            if (course is null)
            {
                Console.WriteLine($"Course with Id {courseId} not found.");
                return;
            }

            course.IsPublished = true;
            course.PublishedAt ??= DateTime.Now;
            context.SaveChanges();
            Console.WriteLine($"Published course '{course.Title}' on {course.PublishedAt:yyyy-MM-dd}.");
        }

        static void UnenrollStudent(AppDbContext context, int studentId, int courseId)
        {
            var enrollment = context.Enrollments.Find(studentId, courseId);
            if (enrollment is null)
            {
                Console.WriteLine($"Cannot unenroll: Enrollment (Student={studentId}, Course={courseId}) not found.");
                return;
            }

            context.Enrollments.Remove(enrollment);
            context.SaveChanges();
            Console.WriteLine($"Unenrolled Student {studentId} from Course {courseId}.");
        }

        static void TryDeleteCategoryWithSubCategories(AppDbContext context, int categoryId)
        {
            var category = context.Categories.FirstOrDefault(c => c.Id == categoryId);
            if (category is null)
            {
                Console.WriteLine($"Category {categoryId} not found.");
                return;
            }

            try
            {
                bool hasSubCategories = context.Categories.Any(c => c.ParentCategoryId == categoryId);
                if (hasSubCategories)
                {
                    throw new DbUpdateException($"Cannot delete category '{category.Name}' because it still has sub-categories.");
                }

                context.Categories.Remove(category);
                context.SaveChanges();
                Console.WriteLine($"Deleted category '{category.Name}'.");
            }
            catch (DbUpdateException ex)
            {
                if (context.Entry(category).State != EntityState.Unchanged)
                {
                    context.Entry(category).State = EntityState.Unchanged;
                }

                Console.WriteLine($"Expected DbUpdateException while deleting '{category.Name}': {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        static void SafeDeleteCategory(AppDbContext context, int categoryId)
        {
            var category = context.Categories.FirstOrDefault(c => c.Id == categoryId);
            if (category is null)
            {
                Console.WriteLine($"Safe delete: Category {categoryId} not found.");
                return;
            }

            bool hasSubCategories = context.Categories.Any(c => c.ParentCategoryId == categoryId);
            if (hasSubCategories)
            {
                Console.WriteLine($"Safe delete refused: Category '{category.Name}' still has sub-categories.");
                return;
            }
            bool hasCourses = context.Courses.Any(c => c.CategoryId == categoryId);
            if (hasCourses)
            {
                Console.WriteLine($"Safe delete refused: Category '{category.Name}' still has courses assigned to it.");
                return;
            }

            context.Categories.Remove(category);
            context.SaveChanges();
            Console.WriteLine($"Safe delete succeeded: Removed category '{category.Name}'.");
            
        }

        static void DeleteCourseAndCheckEnrollments(AppDbContext context, int courseId)
        {
            var course = context.Courses.FirstOrDefault(c => c.Id == courseId);
            if (course is null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }

            int beforeCount = context.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments for Course '{course.Title}' before delete: {beforeCount}");

            context.Courses.Remove(course);
            context.SaveChanges();

            int afterCount = context.Enrollments.Count(e => e.CourseId == courseId);
            Console.WriteLine($"Enrollments for Course '{course.Title}' after delete: {afterCount}");
        }

        static void BulkRaisePublishedCoursePrices(AppDbContext context, CourseLevel level)
        {
            int affectedRows = context.Courses
                .Where(c => c.IsPublished && c.Level == level)
                .ExecuteUpdate(setters => setters
                    .SetProperty(c => c.Price, c => c.Price * 1.10m));

            Console.WriteLine($"Bulk price raise (+10%) for published {level} courses affected {affectedRows} row(s).");
        }

        static void BulkDeleteDroppedEnrollments(AppDbContext context)
        {
            int affectedRows = context.Enrollments
                .Where(e => e.Status == EnrollmentStatus.Dropped)
                .ExecuteDelete();

            Console.WriteLine($"Bulk delete of Dropped enrollments affected {affectedRows} row(s).");
        }


    }
}
