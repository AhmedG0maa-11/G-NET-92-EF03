using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Assignment_03
{
    public class Instructor
    {
        public int Id { get; set; }
        public string FullName { get; set; } 
        public string Email { get; set; } 
        public string? Bio { get; set; }
        public DateTime JoinedAt { get; set; }

        public ICollection<Course> Courses { get; set; } = new HashSet<Course>();
    }
}
