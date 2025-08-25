using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Courses_Management_System.Models
{
    public class Course
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public int TeacherId { get; set; }
        public Teacher teacher { get; set; }
    }
}
