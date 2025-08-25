using Courses_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Courses_Management_System.Services
{
    public class CourseService
    {
        //Crud for course

        private readonly CourseDb _context;
        public CourseService(CourseDb context)
        {
            _context = context;
        }

        public List<Course> GetAllCourses()
        {
            return _context.
                Courses.
                Include(c=> c.Students).
                Include(c=> c.teacher).
                ToList();
        }
        public Course GetCourseById(int id)
        {
            return _context.Courses.
                Include(c=> c.Students).
                Include(c=> c.teacher).
                FirstOrDefault(c=>c.ID==id);
        }
        public void AddCourse(string Title, int TeacherID)
        {
            var teacher = _context.Teachers.Find(TeacherID);
            if(teacher == null )
            { 
                throw new Exception("Teacher not found");
            }
            var course = new Course
            {
                Title = Title,
                TeacherId = TeacherID,
                teacher = teacher 
            };
            _context.Courses.Add(course);
            _context.SaveChanges();
        }
        public void UpdateCourse(Course course)
        {
            if(course==null||course.ID==0)
            {
                throw new Exception("Invalid course data");
            }
            _context.Courses.Update(course);
            _context.SaveChanges();
        }
        public void DeleteCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                _context.SaveChanges();
            }

        }
        public  void AddCourseWithMenu()
        {
            Console.WriteLine("Enter Course Title:");
            string title = Console.ReadLine();
            if (string.IsNullOrEmpty(title))
            {
                Console.WriteLine("Title cannot be empty.");
                return;
            }
            var teachers = _context.Teachers.ToList();
            Console.WriteLine("Choose Teacher ");
            foreach (var t in teachers)
            {
                Console.WriteLine($"ID: {t.Id}, Name: {t.Name}");
            }
            Console.WriteLine("Enter Teacher ID:");

            if(!int.TryParse(Console.ReadLine(),out int teacherId))
            {
                Console.WriteLine("invalid id"); 
                return;
            }
            var teacher = _context.Teachers.Find(teacherId);
            if(teacher == null)
            {
                Console.WriteLine("Teacher not found");
                return;
            }
            try
            {
                AddCourse(title, teacherId);
                Console.WriteLine("Course added successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding course: {ex.Message}");
            }

        }
    }
}


