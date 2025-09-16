using tallerLinQ.Models;

namespace tallerLinQ;

public class Program
{
    public static void Main(string[] args)
    {
        var students = new List<Student>
        {
            new Student { id = 1, name = "Javier", age = 23 },
            new Student { id = 2, name = "Jamaica", age = 19 },
            new Student { id = 3, name = "David", age = 29 },
            new Student { id = 4, name = "Juanes", age = 30 },
            new Student { id = 5, name = "Julia", age = 21 },
        };

        var courses = new List<Course>
        {
            new Course { id = 1, title = "C#",  credits = 4 },
            new Course { id = 2, title = "Java",  credits = 4 },
            new Course { id = 3, title = "C++",  credits = 5 },
            new Course { id = 4, title = "Dibujo",  credits = 2 },
            new Course { id = 5, title = "Emprendimiento",  credits = 3 },
        };

        var enrollments = new List<Enrollment>
        {
            new Enrollment { id = 1, studentId = 1, courseId = 1, grade = 4 },
            new Enrollment { id = 2, studentId = 2, courseId = 1, grade = 4 },
            new Enrollment { id = 3, studentId = 4, courseId = 3, grade = 4 },
            new Enrollment { id = 4, studentId = 4, courseId = 4, grade = 4 },
            new Enrollment { id = 5, studentId = 5, courseId = 5, grade = 4 },
        };
        
        //Filtrar estudiantes mayores de 20 años
        var juvenilAdult = from s in students where s.age > 20 select s;
        foreach (var student in juvenilAdult)
        {
            Console.WriteLine($"El estudiante ({student.name}) tiene ({student.age}) años de edad por ende es un adulto joven.");
        }
        
        //Ordenar cursos por creditos
        var coursesCreditsAsc = from c in courses orderby c.credits ascending select c;
        Console.WriteLine("\nCursos ordenados de menor a mayor");
        foreach (var asc in coursesCreditsAsc)
        {
            Console.WriteLine($"curso: {asc.title} \n|-creditos: {asc.credits}\n");
        }
        var coursesCreditsDesc = courses.OrderByDescending(c => c.credits);
        Console.WriteLine("\nCursos ordenados de mayor a menor");
        foreach (var desc in coursesCreditsDesc)
        {
            Console.WriteLine($"curso: {desc.title} \n|-creditos: {desc.credits}\n");
        }
        
        Console.WriteLine("Ingrese el nombre de un curso: ");
        string titleC = Console.ReadLine();
        
        var specificCourse = from c in courses where c.title == titleC select c;
        foreach (var course in specificCourse)
        {
            Console.WriteLine($"{course.title} - {course.credits}");
        }
    }
}