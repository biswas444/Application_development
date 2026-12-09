namespace OOPPrinciples
{
    class Program
    {
        static void Main()
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
        }

        // ---- Task 1: Encapsulation (BankAccount) ----
        static void Task1()
        {
            BankAccount account = new BankAccount("ACC-1001", 500);
            Console.WriteLine($"Account: {account.AccountNumber}, Balance: {account.Balance:C}");

            account.Deposit(250);
            account.Withdraw(100);
            account.Withdraw(1000);   // rejected
            account.Deposit(-50);     // rejected

            Console.WriteLine($"Final balance: {account.Balance:C}");
            Console.WriteLine();
        }

        // ---- Task 2: Inheritance (Vehicle / Car / Motorcycle) ----
        static void Task2()
        {
            VehicleDemo.Car car = new VehicleDemo.Car();
            car.Brand = "Toyota";
            car.Speed = 180;
            car.Seats = 5;

            VehicleDemo.Motorcycle motorcycle = new VehicleDemo.Motorcycle();
            motorcycle.Brand = "Yamaha";
            motorcycle.Speed = 220;
            motorcycle.HasFairing = true;

            car.Start();
            car.DisplayInfo();
            car.Stop();
            Console.WriteLine();

            motorcycle.Start();
            motorcycle.DisplayInfo();
            motorcycle.Stop();
            Console.WriteLine();
        }

        // ---- Task 3: Polymorphism (Printer overloading + Teacher overriding) ----
        static void Task3()
        {
            // Part A: overloading
            Printer printer = new Printer();
            printer.Print("Hello from Print(string)");
            printer.Print(42);
            printer.Print("Repeat me", 3);
            Console.WriteLine();

            // Part B: overriding
            NepaliTeacher nepali = new NepaliTeacher();
            nepali.Name = "Hari";
            nepali.Teaching();
            nepali.SalaryInfo();

            EnglishTeacher english = new EnglishTeacher();
            english.Name = "Emma";
            english.Teaching();       // inherited, not overridden
            english.SalaryInfo();
            Console.WriteLine();
        }

        // ---- Task 4: Abstraction (abstract Vehicle) ----
        static void Task4()
        {
            AbstractionDemo.Car abstractCar = new AbstractionDemo.Car();
            AbstractionDemo.Bike abstractBike = new AbstractionDemo.Bike();

            abstractCar.Display();
            abstractCar.StartEngine();
            abstractCar.StopEngine();
            Console.WriteLine();

            abstractBike.Display();
            abstractBike.StartEngine();
            abstractBike.StopEngine();
            Console.WriteLine();
        }
        // ---- Task 5: OOP combined (ElectronicDevice / ElectronicsStore) ----
static void Task5()
{
    ElectronicsStore store = new ElectronicsStore();

    Laptop laptop = new Laptop("Dell", 999.99);
    Smartphone phone = new Smartphone("Samsung", 699.50);

    store.AddDevice(laptop);
    store.AddDevice(phone);
    store.ShowAllDeviceDetails();

    store.RemoveDevice(phone);
    store.ShowAllDeviceDetails();
}
    }
}