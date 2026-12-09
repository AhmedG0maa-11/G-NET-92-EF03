using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_03
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(i => i.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(i => i.Bio)
                   .HasMaxLength(500);

            builder.Property(i => i.JoinedAt)
                   .IsRequired();

            builder.HasData(
                new Instructor
                {
                    Id = 1,
                    FullName = "Ahmed Hassan",
                    Email = "ahmed.hassan@platform.edu",
                    Bio = ".NET & Backend",
                    JoinedAt = new DateTime(2024, 1, 10)
                },
                new Instructor
                {
                    Id = 2,
                    FullName = "Mona Adel",
                    Email = "mona.adel@platform.edu",
                    Bio = "Full-Stack",
                    JoinedAt = new DateTime(2024, 3, 15)
                },
                new Instructor
                {
                    Id = 3,
                    FullName = "Omar Khaled",
                    Email = "omar.khaled@platform.edu",
                    Bio = null,
                    JoinedAt = new DateTime(2024, 6, 1)
                }
            );
        }
    }
}
