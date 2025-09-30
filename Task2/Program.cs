using System;

namespace OOPSAndDelegatesDemo
{
    
   
    public abstract class Employee 
    {
       
        private string _name;
        public string Name
        {
            get { return _name; } 
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new Exception("Name cannot be empty"); 
                _name = value;
            }
        }

        public int Id { get; set; }
        public string Role { get; set; }

        
        public abstract void Work(); 

       
        public virtual void ShowDetails()
        {
            Console.WriteLine($"ID: {Id}, Name: {Name}, Role: {Role}");
        }
    }

   
    public class Developer : Employee // inherit Id, Name, Role, and Work() from Employee.
    {
        public string ProgrammingLanguage { get; set; }

        public override void Work()
        {
            Console.WriteLine($"{Name} is writing code in {ProgrammingLanguage}.");
        }

        public override void ShowDetails()
        {
            Console.WriteLine($"[Developer] ID: {Id}, Name: {Name}, Role: {Role}, Language: {ProgrammingLanguage}");
        }
    }

    public class Tester : Employee // inherit Id, Name, Role, and Work() from Employee.
    {
        public string Tool { get; set; }

        public override void Work()
        {
            Console.WriteLine($"{Name} is testing software using {Tool}.");
        }

        public override void ShowDetails()
        {
            Console.WriteLine($"[Tester] ID: {Id}, Name: {Name}, Role: {Role}, Tool: {Tool}");
        }
    }

   
    public delegate void EmployeeDelegate(Employee emp);

    class Program
    {
        static void Main(string[] args)
        {
            Developer dev = new Developer()
            {
                Id = 1,
                Name = "Rohit",
                Role = "Developer",
                ProgrammingLanguage = "C#"
            };

            Tester tester = new Tester()
            {
                Id = 2,
                Name = "Priya",
                Role = "Tester",
                Tool = "Selenium"
            };

            // POLYMORPHISM
            Employee emp1 = dev; //Even though emp1 and emp2 are of type Employee, they call the correct Work() method based on the actual object.
            Employee emp2 = tester;

            emp1.Work(); 
            emp2.Work(); 

            // ENCAPSULATION CHECK
            try
            {
                dev.Name = ""; 
            }
            catch (Exception ex)
            {
                Console.WriteLine("Encapsulation Check: " + ex.Message);
            }

            // DELEGATES
            EmployeeDelegate del = ShowEmployeeDetails;
            del(dev);
            del(tester);

            Console.ReadLine();
        }

        public static void ShowEmployeeDetails(Employee emp)
        {
            Console.WriteLine("\nDelegate Called:");
            emp.ShowDetails();
        }
    }
}
