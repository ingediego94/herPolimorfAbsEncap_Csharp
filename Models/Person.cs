namespace herencia_Csharp.Models;

public abstract class Person
{
    // Properties:
    protected string Name { get; set; }
    protected string Lastname { get; set; }
    protected int Age { get; set; }
    protected string Email { get; set; }
    protected bool Status { get; set; }
    
    
    // Constructor:
    public Person(string name, string lastname, int age, string email, bool status)
    {
        Name = name;
        Lastname = lastname;
        Age = age;
        Email = email;
        Status = status;
    }
    
    
    // Inheritable Method:
    public virtual void Greeting()
    {
        Console.WriteLine($"Hola, soy {Name} {Lastname}, tengo {Age}, mi correo es {Email} y mi estado actual es: '{Status}'.");
    }
    
}