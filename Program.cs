using herencia_Csharp.Models;
using herencia_Csharp.Services;

class Program
{
    public static void Main(string[] args)
    {
        List<Student> estudiantes = new List<Student>();
        
        Student estudiante1 = new Student(1, "4A", "Felipe", "Velasquez", 23, "felipe.p@gmail.com", true);
        Student estudiante2 = new Student(2, "5C", "Maria", "Sánchez", 14, "maria.s@gmail.com", false);        
        
        estudiantes.Add(estudiante1);
        estudiantes.Add(estudiante2);
        
        StudentLogic.RequestStudents(estudiantes);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nEl listado de todos los estudiantes es: ");
        Console.ForegroundColor = ConsoleColor.White;
        int counter = 1;
        foreach (var e in estudiantes)
        {
            Console.WriteLine($"{counter}) {e.GetInfo()}");
            counter++;
        }
        Console.ResetColor();
    }
}
