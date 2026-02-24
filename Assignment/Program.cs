
namespace PrinciplesDemo
{
    // 1) KISS – Leap Year checker modified to commit
    //Keep logic simple and straightforward.
    public static class LeapYearChecker
    {
        public static bool IsLeapYear(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }
    }
    public static class Kiss
    {
        public static void Run()
        {
            Console.WriteLine(LeapYearChecker.IsLeapYear(2024)); 
            Console.WriteLine(LeapYearChecker.IsLeapYear(2100)); 
        }
    }

    // 2) DRY – Greeting Generator
    //The greeting logic lives in one method and is reused wherever needed.
    //Called the same function with different inputs instead of repeating similar if/else code.
    public static class GreetingMaker
    {
        public static string GetGreeting(int hour)
        {
            return hour < 12 ? "Good Morning!"
                 : hour < 17 ? "Good Afternoon!"
                 : "Good Evening!";
        }
    }
    public static class Dry
    {
        public static void Run()
        {
            Console.WriteLine(GreetingMaker.GetGreeting(9));
            Console.WriteLine(GreetingMaker.GetGreeting(14));
            Console.WriteLine(GreetingMaker.GetGreeting(20));
        }
    }

    // 3) Inheritance – Vehicles
    //Common behaviour is defined once in the base.
    // Subclasses (Car, Bicycle, Boat) reuse it and can extend with their own specific members.
    class Vehicle
    {
        public int Speed = 0;
        public void Go()
        {
            Console.WriteLine("This vehicle is moving!");
        }
    }

    class Car : Vehicle
    {
        public int Wheels = 4;
    }

    class Bicycle : Vehicle
    {
        public int Wheels = 2;
    }



    public static class Inheritance
    {
        public static void Run()
        {
            Car car = new Car();

            Console.WriteLine(car.Speed);
            Console.WriteLine(car.Wheels);
            car.Go();

        }
    }

    // 4) Polymorphism – Smartphone (Interfaces)
    // One object (Smartphone) can be used for multiple activities such as GPS, camera, cell phone etc.
    public interface ICellPhone
    {
        void Call(string number);
    }

    public interface ICamera
    {
        void TakePhoto();
    }

    public interface IGps
    {
        void Navigate(string destination);
    }

    public class Smartphone : ICellPhone, ICamera, IGps
    {
        public void Call(string number)
        {
            Console.WriteLine("Calling " + number + "...");
        }

        public void TakePhoto()
        {
            Console.WriteLine("Photo taken with smartphone camera.");
        }

        public void Navigate(string destination)
        {
            Console.WriteLine("Navigating to " + destination + " using GPS.");
        }
    }

    public static class Polymorphism
    {
        public static void Run()
        {
            Smartphone phone = new Smartphone();

            ICellPhone cell = phone;
            ICamera camera = phone;
            IGps gps = phone;

            cell.Call("1234567890");
            camera.TakePhoto();
            gps.Navigate("Pune Railway Station");
        }
    }

    // 5) Encapsulation – Bank
    // Balance is private and access is controlled through methods.
    public class BankAccount
    {
        private decimal balance;

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited {amount}. New balance: {balance}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive.");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew {amount}. Remaining balance: {balance}");
            }
            else
            {
                Console.WriteLine("Invalid withdrawal attempt.");
            }
        }

        public decimal GetBalance() => balance;
    }

    public static class Encapsulation
    {
        public static void Run()
        {
            BankAccount account = new BankAccount();
            account.Deposit(1000m);
            account.Withdraw(300m);
            Console.WriteLine($"Final balance: {account.GetBalance()}");
        }
    }

    // 6) SRP – Single Responsibility
    // Principle: SRP – Each class has one reason to change: PizzaOrder holds data, OrderPrinter prints it.
    // Splitting responsibilities keeps classes small and easier to maintain and test.
    class PizzaOrder
    {
        public string Name, Type;
        public int Qty;

        public PizzaOrder(string n, string t, int q)
        {
            Name = n; Type = t; Qty = q;
        }
    }

    class OrderPrinter
    {
        public void Print(PizzaOrder o)
        {
            Console.WriteLine($"{o.Name} ordered {o.Qty} {o.Type}");
        }
    }

    public static class Srp
    {
        public static void Run()
        {
            var order = new PizzaOrder("Arnav", "Margherita", 2);
            new OrderPrinter().Print(order);
        }
    }

    // 7) OCP – Open/Closed Principle
    //Robot works with the ITask and new tasks are added as new classes.
    //We extend behaviour by creating new ITask implementations without modifying Robot.
    interface ITask
    {
        void Perform();
    }

    class PickUp : ITask
    {
        public void Perform() => Console.WriteLine("Robot picks up an object.");
    }

    class Drop : ITask
    {
        public void Perform() => Console.WriteLine("Robot drops an object.");
    }
    
    class Punch : ITask         //added new class
    {
        public void Perform() => Console.WriteLine("Robot punches");
    }

    class Robot
    {
        public void Execute(ITask task)
        {
            task.Perform();
        }
    }

    public static class Ocp
    {
        public static void Run()
        {
            var robot = new Robot();

            ITask pickUpTask = new PickUp();
            robot.Execute(pickUpTask);

            ITask dropTask = new Drop();
            robot.Execute(dropTask);

            ITask punchTask = new Punch();
            robot.Execute(punchTask);
        }
    }

    // 8) LSP – Liskov Substitution
    // Subtypes (Bike, BicycleLsp) honour the base contract of TwoWheeler.Ride().
    // Anywhere a TwoWheeler is expected, a derived type can be substituted without breaking behaviour.
    class TwoWheeler
    {
        public virtual void Ride()
        {
            Console.WriteLine("TWOWHEELER is moving forward.");
        }
    }

    class Bike : TwoWheeler
    {
        public override void Ride()
        {
            Console.WriteLine("BIKE is riding on the road.");
        }
    }

    class BicycleLsp : TwoWheeler 
    {
        public override void Ride()
        {
            Console.WriteLine("BICYCLE is pedalling forward.");
        }
    }

    public static class Lsp
    {
        public static void Run()
        {
            TwoWheeler ride1 = new Bike();
            ride1.Ride();

            TwoWheeler ride2 = new BicycleLsp();
            ride2.Ride();
        }
    }

    // 9) ISP – Interface Segregation
    // Interfaces (IPrinter, IScanner, IFax) .
    // Each class implements only what it needs, MultiFunctionMachine composes all capabilities.
    interface IPrinter { void Print(); }
    interface IScanner { void Scan(); }
    interface IFax { void Fax(); }

    class PrinterOnly : IPrinter
    {
        public void Print() => Console.WriteLine("Printing document.");
    }

    class MultiFunctionMachine : IPrinter, IScanner, IFax
    {
        public void Print() => Console.WriteLine("Print complete.");
        public void Scan() => Console.WriteLine("Scan complete.");
        public void Fax() => Console.WriteLine("Fax complete.");
    }

    public static class Isp
    {
        public static void Run()
        {
            PrinterOnly printer = new PrinterOnly();
            printer.Print();

            MultiFunctionMachine mfm = new MultiFunctionMachine();
            mfm.Print();
            mfm.Scan();
            mfm.Fax();
        }
    }

    // 10) DIP – Dependency Inversion
    // High-level modules (Checkout) should depend on abstractions (IPayment)
    // This allows us to switch payment methods (CashPayment, CardPayment) without modifying Checkout.
    public static class Dip
    {
        public static void Run()
        {
            IPayment cash = new CashPayment();
            Checkout checkout1 = new Checkout(cash);
            checkout1.ProcessOrder(450);

            IPayment card = new CardPayment();
            Checkout checkout2 = new Checkout(card);
            checkout2.ProcessOrder(950);
        }
    }

    interface IPayment
    {
        void Pay(int amount);
    }

    class CashPayment : IPayment
    {
        public void Pay(int amount)
        {
            Console.WriteLine("Paid " + amount + " in Cash.");
        }
    }

    class CardPayment : IPayment
    {
        public void Pay(int amount)
        {
            Console.WriteLine("Paid " + amount + " using Card.");
        }
    }

    class Checkout
    {
        private IPayment payment;

        public Checkout(IPayment paymentMethod)
        {
            this.payment = paymentMethod; 
        }

        public void ProcessOrder(int amount)
        {
            payment.Pay(amount);        
        }
    }

    //  Single Entry Point
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== KISS: LeapYear ===");
            Kiss.Run();

            Console.WriteLine("\n=== DRY: Greeting Maker ===");
            Dry.Run();

            Console.WriteLine("\n=== Inheritance: Vehicles ===");
            Inheritance.Run();

            Console.WriteLine("\n=== Polymorphism: Smartphone ===");
            Polymorphism.Run();

            Console.WriteLine("\n=== Encapsulation: Bank ===");
            Encapsulation.Run();

            Console.WriteLine("\n=== SRP: Pizza Order ===");
            Srp.Run();

            Console.WriteLine("\n=== OCP: Robot Tasks ===");
            Ocp.Run();

            Console.WriteLine("\n=== LSP: Two Wheelers ===");
            Lsp.Run();

            Console.WriteLine("\n=== ISP: Printers ===");
            Isp.Run();


            Console.WriteLine("\n=== DIP: Payment Methods ===");
            Dip.Run();

            Console.WriteLine("\n=== All demos completed ===");
        }
    }
}