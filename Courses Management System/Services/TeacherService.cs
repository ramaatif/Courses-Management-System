using Courses_Management_System.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Courses_Management_System.Services
{
    public class TeacherService
    {
        //Crud for Teacher
        private readonly CourseDb _context;
        public TeacherService(CourseDb context)
        {
            _context = context;
        }
       public  void AddTeacherWithMenu()
        {
            Console.WriteLine("Enter Teacher Name:");
            string name = Console.ReadLine();
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }
            AddTeacher(name);
            Console.WriteLine("Teacher added successfully");

        }
        public List<Teacher> GetAllTeachers()
        {
            return _context.Teachers.
                Include(t=> t.Courses).
                ToList();
        }
        public Teacher GetTeacherById(int id)
        {
            return _context.Teachers.
                Include(t=> t.Courses).
                FirstOrDefault(t=> t.Id==id);
        }
        public void AddTeacher(string name )
        {
            var teacher = new Teacher
            {
                Name = name,
        
            };
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
        }
        public void UpdateTeacher(Teacher teacher)
        {
            if (teacher == null || teacher.Id == 0)
            { throw new ArgumentException("Invalid teacher data"); }

            _context.Teachers.Update(teacher);
            _context.SaveChanges();
        }
        public void DeleteTeacher(int id)
        {
            var teacher = _context.Teachers.Find(id);
            if (teacher != null)
            {
                _context.Teachers.Remove(teacher);
                _context.SaveChanges();
            }
        }

    }
}
