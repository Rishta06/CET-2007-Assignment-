using CET2007IoTDeviceMonitor.Data;
using CET2007IoTDeviceMonitor.Models;
using CET2007IoTDeviceMonitor.Services;

namespace CET2007IoTDeviceMonitor.UI
{
    public class ConsoleUI
    {
        private readonly IDeviceService _service;
        private readonly JsonRepository<SensorReading> _readingRepository =
            new("readings.json");

        public ConsoleUI(IDeviceService service)
        {
            _service = service;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n=== CET2007 IoT Device Monitor ===");
                Console.WriteLine("1. View all devices");
                Console.WriteLine("2. Add temperature sensor");
                Console.WriteLine("3. Add motion sensor");
                Console.WriteLine("4. Search device by name");
                Console.WriteLine("5. Record sensor reading");
                Console.WriteLine("6. View low battery devices");
                Console.WriteLine("7. View sensor readings");
                Console.WriteLine("8. Sort devices by battery");
                Console.WriteLine("9. Sort devices by name");
                Console.WriteLine("10. Save readings to JSON");
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");

                string option = Console.ReadLine() ?? "";

                try
                {
                    switch (option)
                    {
                        case "1": ViewDevices(_service.GetAllDevices()); break;
                        case "2": AddTemperatureSensor(); break;
                        case "3": AddMotionSensor(); break;
                        case "4": SearchDevices(); break;
                        case "5": RecordReading(); break;
                        case "6": ViewDevices(_service.GetLowBatteryDevices()); break;
                        case "7": ViewReadings(); break;
                        case "8": ViewDevices(_service.SortByBattery()); break;
                        case "9": ViewDevices(_service.SortByName()); break;
                        case "10": SaveReadings(); break;
                        case "0": return;
                        default: Console.WriteLine("Invalid option."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private void ViewDevices(List<Device> devices)
        {
            if (devices.Count == 0)
            {
                Console.WriteLine("No devices found.");
                return;
            }

            foreach (var device in devices)
                Console.WriteLine(device.GetStatusLine());
        }

        private void AddTemperatureSensor()
        {
            string id = ReadText("Device ID: ");
            string name = ReadText("Name: ");
            string location = ReadText("Location: ");
            int battery = ReadInt("Battery level (0-100): ");
            double maxTemperature = ReadDouble("Maximum temperature: ");

            _service.AddDevice(new TemperatureSensor(
                id, name, location, battery, maxTemperature));
            Console.WriteLine("Temperature sensor added.");
        }

        private void AddMotionSensor()
        {
            string id = ReadText("Device ID: ");
            string name = ReadText("Name: ");
            string location = ReadText("Location: ");
            int battery = ReadInt("Battery level (0-100): ");
            int sensitivity = ReadInt("Sensitivity (1-10): ");

            _service.AddDevice(new MotionSensor(
                id, name, location, battery, sensitivity));
            Console.WriteLine("Motion sensor added.");
        }

        private void SearchDevices()
        {
            string text = ReadText("Search name: ");
            ViewDevices(_service.SearchByName(text));
        }

        private void RecordReading()
        {
            string id = ReadText("Device ID: ");
            double value = ReadDouble("Reading value: ");
            string unit = ReadText("Unit: ");
            _service.RecordReading(id, value, unit);
            Console.WriteLine("Reading recorded.");
        }

        private void ViewReadings()
        {
            var readings = _service.GetReadings();
            if (readings.Count == 0)
            {
                Console.WriteLine("No readings found.");
                return;
            }

            foreach (var reading in readings)
                Console.WriteLine(reading);
        }

        private void SaveReadings()
        {
            _readingRepository.Save(_service.GetReadings());
            Logger.Instance.Log("Readings saved to readings.json");
            Console.WriteLine("Readings saved to readings.json.");
        }

        private string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim();
                if (value.Length > 0) return value;
                Console.WriteLine("Value cannot be empty.");
            }
        }

        private int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Enter a whole number.");
            }
        }

        private double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double value))
                    return value;
                Console.WriteLine("Enter a number.");
            }
        }
    }
}