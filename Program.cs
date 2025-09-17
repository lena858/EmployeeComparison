using System;   // Import System namespace to use Console and basic classes

namespace EmployeeComparison
{
    // Create an Employee class with Id, FirstName, and LastName properties
    class Employee
    {
        public int Id { get; set; }             // Property to hold employee Id
        public string FirstName { get; set; }   // Property to hold employee first name
        public string LastName { get; set; }    // Property to hold employee last name

        // Overload the == operator to compare Employee objects by Id
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // If both are null, or both are same object, return true
            if (ReferenceEquals(emp1, emp2))
                return true;

            // If one is null, but not both, return false
            if (emp1 is null || emp2 is null)
                return false;

            // Compare Id properties
            return emp1.Id == emp2.Id;
        }

        // Overload the != operator (must be paired with ==)
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            return !(emp1 == emp2);
        }

        // Override Equals to match the == operator logic
        public override bool Equals(object obj)
        {
            if (obj is Employee emp)
            {
                return this.Id == emp.Id;
            }
            return false;
        }

        // Override GetHashCode when overriding Equals
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }

    // Main Program class
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instantiate first Employee object and assign values
            Employee emp1 = new Employee { Id = 1, FirstName = "John", LastName = "Smith" };

            // Instantiate second Employee object and assign values
            Employee emp2 = new Employee { Id = 2, FirstName = "Jane", LastName = "Doe" };

            // Compare emp1 and emp2 using the overloaded == operator
            Console.WriteLine("Are emp1 and emp2 equal? " + (emp1 == emp2));

            // Instantiate a third Employee with the same Id as emp1
            Employee emp3 = new Employee { Id = 1, FirstName = "Mike", LastName = "Johnson" };

            // Compare emp1 and emp3 (should be true because Id is the same)
            Console.WriteLine("Are emp1 and emp3 equal? " + (emp1 == emp3));

            // Keep console open until Enter is pressed
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
