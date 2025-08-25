using Courses_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Courses_Management_System.Services
{
    public class StudentService
    {
        private readonly CourseDb _context;
        public StudentService(CourseDb context)
        {
            _context = context;
        }
       public  void AddStudentWithMenu()
        {

            Console.WriteLine("Enter Student Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Student Email:");
            string email = Console.ReadLine();
            Console.WriteLine("Choose Course ");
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
            return _context.Students.Include(s=> s.Courses).ToList();
        }
        public Student GetStudentById(int id)
        {
            return _context.
                Students.
                Include(s=>s.Courses).
                ThenInclude(c=>c.teacher).
                FirstOrDefault(s=>s.ID==id)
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
        public  void EnrollStudentInCourse(int Courseid,int Studentid)
        {
            ررررر

        }


    }
}
