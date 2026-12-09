using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_03
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Description)
                   .HasMaxLength(400);

            builder.HasOne(c => c.ParentCategory)
                   .WithMany(c => c.SubCategories)
                   .HasForeignKey(c => c.ParentCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Category { Id = 1, Name = "Programming", Description = "Software development tracks", ParentCategoryId = null },
                new Category { Id = 2, Name = "Backend", Description = "Server-side & APIs", ParentCategoryId = 1 },
                new Category { Id = 3, Name = "ASP.NET", Description = "ASP.NET Core & EF Core", ParentCategoryId = 2 },
                new Category { Id = 4, Name = "Frontend", Description = "UI & web interfaces", ParentCategoryId = 1 },
                new Category { Id = 5, Name = "Databases", Description = "SQL & data modeling", ParentCategoryId = null }
            );
        }
    }
}
