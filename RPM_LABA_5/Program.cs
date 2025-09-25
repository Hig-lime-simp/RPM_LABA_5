using System;

namespace Фабричный_метод
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА ПОЧТОВОЙ ДОСТАВКИ ===\n");

            Console.WriteLine(" СОЗДАНИЕ ТРАНСПОРТА И ОТДЕЛЬНАЯ ДОСТАВКА:");
            Console.WriteLine();

            MailService airMail = new AirMail("7ер");
            MailService groundTruckMail = new GroundMail("Наземная почта", "Почта России");
            MailService groundTrainMail = new GroundMail("Железнодорожная почта", "РЖД");

            Transport airplane = airMail.Create();
            Transport truck = groundTruckMail.Create();
            Transport train = groundTrainMail.Create();

            Console.WriteLine("\n--- Начало доставки ---");
            airplane.Deliver();
            truck.Deliver();
            train.Deliver();

            Console.WriteLine("\n\n2. ИСПОЛЬЗОВАНИЕ МЕТОДА SENDMAIL:");
            Console.WriteLine();

            airMail.SendMail();
            groundTruckMail.SendMail();
            groundTrainMail.SendMail();

            Console.WriteLine("\n\n3. РАЗНЫЕ СЦЕНАРИИ НАЗЕМНОЙ ПОЧТЫ:");
            Console.WriteLine();

            MailService cityMail = new GroundMail("Городская доставка", "truck");
            MailService intercityMail = new GroundMail("Междугородная доставка", "train");
            MailService defaultMail = new GroundMail("Стандартная доставка"); 

            cityMail.SendMail();
            intercityMail.SendMail();
            defaultMail.SendMail();

            Console.WriteLine("\n=== ВСЕ ОПЕРАЦИИ УСПЕШНО ЗАВЕРШЕНЫ ===");
            Console.ReadLine();
        }
    }

    abstract class MailService
    {
        public string Name { get; set; }

        public MailService(string n)
        {
            Name = n;
        }

        abstract public Transport Create();

        public void SendMail()
        {
            Transport transport = Create();
            transport.Deliver();
        }
    }

    class AirMail : MailService
    {
        public AirMail(string name) : base(name) { }

        public override Transport Create()
        {
            Console.WriteLine("Создан самолет для: " + Name);
            return new Airplane();
        }
    }

    class GroundMail : MailService
    {
        private readonly string _transportType;

        public GroundMail(string name, string transportType = "truck") : base(name)
        {
            _transportType = transportType.ToLower();
        }

        public override Transport Create()
        {
            Transport transport = _transportType switch
            {
                "truck" => new Truck(),
                "train" => new Train(),
                _ => new Truck() 
            };

            Console.WriteLine($"Создан {transport.GetType().Name} для: {Name}");
            return transport;
        }
    }

    interface Transport
    {
        void Deliver();
    }

    class Truck : Transport
    {
        public void Deliver()
        {
            Console.WriteLine(" Грузовик доставляет почту по дороге");
        }
    }

    class Airplane : Transport
    {
        public void Deliver()
        {
            Console.WriteLine(" Самолет доставляет почту по воздуху");
        }
    }

    class Train : Transport
    {
        public void Deliver()
        {
            Console.WriteLine(" Поезд доставляет почту по рельсам");
        }
    }
}