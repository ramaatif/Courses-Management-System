using Courses_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Courses_Management_System.Services
{
    public class StudentService
    {
        private readonly CourseDb _context;
        public StudentService(CourseDb context)
        {
            _context = context;
        }
        public void AddStudentWithMenu()
        {

            Console.WriteLine("Enter Student Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Student Email:");
            string email = Console.ReadLine();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                Console.WriteLine("Name and Email cannot be empty.");
                return;
            }
            AddStudent(name, email);
            Console.WriteLine("Student added successfully");

        }
        public List<Student> GetAllStudents()
        {
            return _context.Students.
                Include(s => s.Courses).
                ThenInclude(t => t.teacher).
                ToList();
        }
        public Student GetStudentById(int id)
        {
            return _context.
                Students.
                Include(s => s.Courses).
                ThenInclude(c => c.teacher).
                FirstOrDefault(s => s.ID == id)
                ;
        }
        public void AddStudent(string name, string email)
        {
            var student = new Student
            {
                Name = name,
                Email = email,
            };
            _context.Students.Add(student);
            _context.SaveChanges();
        }
        public void UpdateStudent(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }
        public void DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);

            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
        public void EnrollStudentInCourse(int Courseid, int Studentid)
        {
            var student = _context.Students.Find(Studentid);
            var course = _context.Courses.Find(Courseid);
            if (student == null || course == null)
            {
                throw new Exception("course or student not found");
            }
            student.Courses.Add(course);
            _context.SaveChanges();

        }
        public void ViewAllStudents()
        {
            var students = _context.Students.
                Include(s => s.Courses).
                 ThenInclude(c => c.teacher).
                 ToList();


            Console.WriteLine("\nAll Students :");
            if (!students.Any())
            {
                Console.WriteLine("No students found.");
                return;
            }
            
            foreach (var s in students)
            {
                Console.WriteLine($"    ID: {s.ID}, Name: {s.Name}, Email: {s.Email}");
                if (s.Courses.Any())
                {
                    Console.WriteLine(" Enroll in  :");
                    foreach (var c in s.Courses)
                    {
                        Console.WriteLine($"ID: {c.ID}, Title: {c.Title},Teacher :{c.teacher.Name}");

                    }
                }
                else { Console.WriteLine("No enrolled courses"); }
            }

        }


    }
}
