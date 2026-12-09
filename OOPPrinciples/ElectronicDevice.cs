namespace OOPPrinciples
{
    public abstract class ElectronicDevice
    {
        private readonly string brand;
        private readonly double price;

        public ElectronicDevice(string brand, double price)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(brand);

            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
            }

            this.brand = brand;
            this.price = price;
        }

        public string Brand
        {
            get { return brand; }
        }

        public double Price
        {
            get { return price; }
        }

        public abstract void ShowInfo();
    }

    public class Laptop : ElectronicDevice
    {
        public Laptop(string brand, double price) : base(brand, price)
        {
        }

        public void TurnOnBattery()
        {
            Console.WriteLine($"{Brand} laptop battery mode is on.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Laptop | Brand: {Brand} | Price: {Price:C}");
        }
    }

    public class Smartphone : ElectronicDevice
    {
        public Smartphone(string brand, double price) : base(brand, price)
        {
        }

        public void EnableCamera()
        {
            Console.WriteLine($"{Brand} smartphone camera enabled.");
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Smartphone | Brand: {Brand} | Price: {Price:C}");
        }
    }

    public class ElectronicsStore
    {
        private readonly List<ElectronicDevice> devices = new();

        public void AddDevice(ElectronicDevice device)
        {
            ArgumentNullException.ThrowIfNull(device);
            devices.Add(device);
            Console.WriteLine($"Added: {device.Brand}");
        }

        public void RemoveDevice(ElectronicDevice device)
        {
            ArgumentNullException.ThrowIfNull(device);

            if (devices.Remove(device))
            {
                Console.WriteLine($"Removed: {device.Brand}");
            }
            else
            {
                Console.WriteLine($"Device not found: {device.Brand}");
            }
        }

        public void ShowAllDeviceDetails()
        {
            Console.WriteLine("--- All devices ---");
            foreach (ElectronicDevice device in devices)
            {
                device.ShowInfo();

                // Downcast to call child-specific methods
                if (device is Laptop laptop)
                {
                    laptop.TurnOnBattery();
                }
                else if (device is Smartphone phone)
                {
                    phone.EnableCamera();
                }
            }
        }
    }
}