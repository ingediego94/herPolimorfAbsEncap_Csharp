namespace herencia_Csharp.Models;

public class Student : Person
{
    // Properties (new):
    private int IdStudent { get; set; }
    private string Course { get; set; }

    
    // Constructor method (student)
    public Student(int idStudent, string course, string name, string lastname, int age, string email, bool status) 
        : base(name, lastname, age, email, status)
    {
        IdStudent = idStudent;
        Course = course;
    }
    
    
    // Inheritable method:
    public override void Greeting()
    {
        int num1 = Convert.ToInt32(Console.ReadLine());
        int num2 = Convert.ToInt32(Console.ReadLine());
        int result = num1 + num2;
        
        Console.WriteLine($"Hola, soy {Name} {Lastname}, tengo {Age}, mi correo es {Email} y mi estado actual es: '{Status}'.");
        Console.WriteLine($"El resultado de la suma es: {result}");

    }

    public string GetInfo()
    {
        return $"ID: {IdStudent}, Curso: {Course}, Nombre: {Name} {Lastname}, Edad: {Age}, Email: {Email}, Estado: {Status}";
    }
}