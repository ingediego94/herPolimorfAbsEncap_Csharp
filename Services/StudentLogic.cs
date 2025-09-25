using herencia_Csharp.Models;

namespace herencia_Csharp.Services;

public class StudentLogic
{
    public static void RequestStudents(List<Student> estudiantesParam )
    {
        string again = "si";

        while (again == "si")
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("--- Write the next data ---");
            Console.ResetColor();
            
            Console.Write("Nombre:  ");
            string inputName = Console.ReadLine().ToLower().Trim();

            Console.Write("Apellido:  ");
            string inputLastname = Console.ReadLine().ToLower().Trim();

            Console.Write("Edad:  ");
            int inputAge = int.Parse(Console.ReadLine().Trim());

            Console.Write("Email:  ");
            string inputEmail = Console.ReadLine().Trim();

            Console.Write("Id-Estudiante:  ");
            int inputIdStudent= int.Parse(Console.ReadLine().Trim());
            
            Console.Write("Curso:  ");
            string inputCourse = Console.ReadLine().Trim();
            
            Console.Write("Estado (true/false):  ");
            bool inputStatus = bool.Parse(Console.ReadLine().Trim().ToLower());
            
            
            if (again != "si" )
            {
                break;
            }
            //Adding info to a Student directory:
            Student studObject = new Student(
                inputIdStudent,
                inputCourse,
                inputName,
                inputLastname,
                inputAge,
                inputEmail,
                inputStatus
            );
            
            // Add info to the Student's list:
            estudiantesParam.Add(studObject);
            
            // Do you want to add another student?
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Desea agregar otro estudiante? (si/no)  ");
            Console.ResetColor();
            
            again = Console.ReadLine().ToLower().Trim();
        }
        
        
        Console.WriteLine("Thank you for registering.");
    }
    

}