
using Courses_Management_System;
using Courses_Management_System.Models;
using Courses_Management_System.Services;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Student Registration Application");
        bool keeprunning = true;
        while (keeprunning)
        {
            Console.WriteLine("\n Main Menu: ");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Teacher");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. EnrollStudentInCourse");
            Console.WriteLine("5. View All Students");
            Console.WriteLine("6. Exit");
            Console.WriteLine("Enter your choice :");
            string userChoice = Console.ReadLine();
            if (!int.TryParse(userChoice, out int result))
            {
                Console.WriteLine("Invalid input, please enter numbers between 1 and 5");

            }
            try
            {
                using (var context = new CourseDb())
                {
                    var StudentService = new StudentService(context);
                    var CourseService = new CourseService(context);
                    var TeacherService = new TeacherService(context);

                    switch (result)
                    {
                        case 1:
                            StudentService.AddStudentWithMenu();
                            break;
                        case 2:
                            TeacherService.AddTeacherWithMenu();
                            break;
                        case 3:
                            CourseService.AddCourseWithMenu();
                            break;
                        case 4:
                            EnrolledStudentsToCourse(StudentService,CourseService);
                            break;
                        case 5:
                            ViewAllStudents(StudentService);
                            break;

                        case 6:
                            keeprunning = false;
                            Console.WriteLine("Exiting the application...");
                            return;
                        default:
                            Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }

    #region MethodsOfServices




    #endregion

    public static void EnrolledStudentsToCourse(StudentService studentService, CourseService courseService)
    {
        var student = studentService.GetAllStudents();
        var course = courseService.GetAllCourses();
        Console.WriteLine("Students:");
        foreach (var s in student)
        {
            Console.WriteLine($"ID: {s.ID}, Name: {s.Name}, Email: {s.Email}");
        }

        Console.WriteLine("Enter Student id to enroll");
        if (!int.TryParse(Console.ReadLine(), out int studentId))
        {
            Console.WriteLine("Invalid input for Student ID.");
            return;
        }
        Console.WriteLine("Courses:");

        foreach (var c in course)
        {
            Console.WriteLine($"ID: {c.ID}, Title: {c.Title}");
        }
        Console.WriteLine("Enter course id :");
        if (!int.TryParse(Console.ReadLine(), out int courseId))
        {
            Console.WriteLine("Invalid input for Course ID.");
            return;
        }
        try
        {
            studentService.EnrollStudentInCourse(courseId, studentId);
            Console.WriteLine("Enrolled Successfully ");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }




    }
    public static void ViewAllStudents(StudentService studentService)
    {
        var students = studentService.GetAllStudents();

        Console.WriteLine("\nAll Students :");
        if(!students.Any())
        {
            Console.WriteLine("No students found.");
            return;
        }
        
        foreach (var s  in students)
        {
            Console.WriteLine($"ID: {s.ID}, Name: {s.Name}, Email: {s.Email}");


        }

    }
}
