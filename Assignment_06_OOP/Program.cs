namespace Assignment_06_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 Q1
            //Abstraction is the process of exposing only what the user
            //needs and hiding how it is implemented

            //difference Between Abstraction & Encapsulation:
            //Abstraction ==> Hides implementation details , Achieved using interfaces ,abstract classes , Focuses on what an object does
            //Encapsulation ==> Hides data , Achieved using access modifiers , Focuses on how data is accessed

            //Example 
            // Bank System
            //Abstraction:The customer uses the bank services (deposit/withdraw) without knowing the internal system
            //Encapsulation: The account balance is private and cannot be accessed directly
            //                it can only be modified through methods like Deposit() and Withdraw()
            #endregion

            #region Part 01 Q2
            //difference between an abstract class and an interface:
            //1- Multiple inheritance
            //  * Interface supports multiple inheritance 
            //  * Abstract Class does not (single inheritance only)
            //2-Implementation
            // * Interface no implementation (only signatures)
            // * Abstract Class can have implemented methods
            //3-Fields & Constructors
            // * Interface no fields or constructors
            // * Abstract Class can have both
            //4-Coupling
            // * Interface more flexible 
            //  *Abstract Class less flexible

            //when to use each:
            // * Use Interface when: You need multiple inheritance , You need flexibility and loose coupling , You want to define a contract (behavior only)
            // * Use Abstract Class when: You need shared implementation,  You need fields or constructors , There is an "is-a" relationship
            #endregion

            #region Part 01 Q3
            //a)
            //no, we can not write  Appliance a = new Appliance("LG");
            //as Appliance is an abstract class so can not be created

            //b) 
            //PowerConsumption() 
            // Abstract method has no implementation, 
            //why abstract? Because each appliance has different power consumption

            //Status()
            //virtual method , Has a default implementation
            //why virtual ? Most appliances can use standby, But some (like WashingMachine) may change it to Washing

            //Label()
            //concrete method, Fully implemented
            //why concrete? Because it uses: Brand , PowerConsumption()
            //              So it's common logic for all appliances

            //c)
            //Toaster does NOT override Status() , (toaster.Status();)
            // returns standby
            // because It uses the default implementation from the base class (Appliance)

            #endregion

            #region Part 01 Q4
            //a) 
            //partial class allows you to split a single class definition across multiple files
            //the compiler merges them into one class

            //Better organization of large classes , multiple developers can work on different parts
            //Easier maintenance and readability

            //b)
            //A method declared with partial , May or may not have an implementation
            //Is usually used inside partial classes
            // if deleted: yes,the code will still compile
            //The compiler removes the method call completely , It behaves as if it never existed

            //c)
            //Extension method lets you add new methods to an existing type
            //without modifying its source code
            //3 Rules: 
            //1-Must be in a static class , 2-Must be a static method
            // 3-First parameter must use this keyword

            //d)
            //Add(19.5, 0.5) ==> 20.0
            //OnCalculated(LastResult) prints: Log: result = 20 
            //ToCurrency() make it with 2 decimal

            // Final output:
            // Log: result = 20
            // 20.00
            #endregion

            #region Part 02 
            Console.WriteLine("=== Cinema Opened ===");

            Ticket t1 = new StandardTicket("Inception", 120, "A5");
            Ticket t2 = new VIPTicket("Avengers", 200, true, 10);
            Ticket t3 = new IMAXTicket("Dune", 180, true);

            t1.Book();
            t2.Book();
            t3.Book();

            Cinema c = new Cinema();
            c.AddTicket(t1);
            c.AddTicket(t2);
            c.AddTicket(t3);
            c.PrintAllTickets();

            Console.WriteLine("--- Polymorphism ---");
            Ticket[] arr = { t1, t2, t3 };

            foreach (var t in arr)
            {
                Console.WriteLine(t.GetType().Name + " => " + t.CalculateFinalPrice().ToString("0.00"));
            }

            Console.WriteLine("--- Receipt ---");
            Console.WriteLine(t2.GetReceipt());

            Console.WriteLine("------ Extension Method: Total Revenue ---");
            Console.WriteLine("Total Revenue: " +arr.TotalRevenue().ToString("0.00"));

            Console.WriteLine("=== Cinema Closed ===");
            #endregion
        }
    }
}
