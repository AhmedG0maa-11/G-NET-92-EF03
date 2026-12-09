using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_03
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string? Description { get; set; }
        public int? ParentCategoryId { get; set; }

        public Category? ParentCategory { get; set; }
        public ICollection<Category> SubCategories { get; set; } = new HashSet<Category>();
        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
