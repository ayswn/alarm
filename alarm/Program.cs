using static System.Net.WebRequestMethods;

namespace alarm
{

    class Service
    {
        public Service(string ? name)
        {
            Name = name;
        }
        public string? Name { get; set; }
        public bool IsSubscribed { get; set; } = false;

        public void SendMessage(string message)
        {
            Console.WriteLine($"{Name}: {message}");
        }

    }

    class AlarmSystem
    {
        public event Action<string> AlarmStarted;
        public void StartAlarm()
        {
            Console.WriteLine("ALARM AKTİVLESDI!");

            Console.Beep(1000,500);
            Console.Beep(1000,500);
            Console.Beep(1000,500);
            AlarmStarted?.Invoke("Siqnal aktivdir!");

        }


    }






    internal class Program
    {
        static void Main(string[] args)
        {
            var smsService = new Service("SMS Service");
            var security = new Service("Security Service");
            var department = new Service("Fire Department");

            AlarmSystem alarmSystem = new AlarmSystem();


            while (true)
            {
                Console.WriteLine("1.SMS Service\n2.Security Service\n3.Fire Department\n4.Alarmi ise sal\n0.Exit\nChoose: ");

                var choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        ToggleSubcribe(smsService, alarmSystem);
                        break;
                    case "2":
                        ToggleSubcribe(security, alarmSystem);
                        break;
                    case "3":
                        ToggleSubcribe(department, alarmSystem);
                        break;
                    case "4":
                        alarmSystem.StartAlarm();
                        break;
                    case "0":

                        return;
                    default:
                        Console.WriteLine("Yanlis");
                        break;
                }


            }

        


        
    }

    static void ToggleSubcribe(Service service, AlarmSystem alarmSystem)
        {
            if (service.IsSubscribed)
            {
                service.IsSubscribed = false;
                alarmSystem.AlarmStarted -= service.SendMessage;
                Console.WriteLine($"{service.Name} abunelikden cixdi");

            }
            else
            {
                service.IsSubscribed = true;
                alarmSystem.AlarmStarted += service.SendMessage;
                Console.WriteLine($"{service.Name} abune olundu");
            }
        }

    }
}
