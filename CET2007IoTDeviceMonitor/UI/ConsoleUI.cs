using CET2007IoTDeviceMonitor.Models;
using CET2007IoTDeviceMonitor.Services;

namespace CET2007IoTDeviceMonitor.UI;

public class ConsoleUI
{
    private readonly IDeviceService _service;

    public ConsoleUI(IDeviceService service)
    {
        _service = service;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== CET2007 IoT Device Monitor ===");
            Console.WriteLine("1. View all devices");
            Console.WriteLine("2. Add temperature sensor");
            Console.WriteLine("3. Add motion sensor");
            Console.WriteLine("4. Search device by name");
            Console.WriteLine("5. Record sensor reading");
            Console.WriteLine("6. View low battery devices");
            Console.WriteLine("7. View sensor readings");
            Console.WriteLine("0. Exit");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine() ?? "";

            try
            {
                switch (choice)
                {
                    case "1": ViewDevices(_service.GetAllDevices()); break;
                    case "2": AddTemperatureSensor(); break;
                    case "3": AddMotionSensor(); break;
                    case "4": SearchDevices(); break;
                    case "5": RecordReading(); break;
                    case "6": ViewDevices(_service.GetLowBatteryDevices()); break;
                    case "7": ViewReadings(); break;
                    case "0": running = false; break;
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

        foreach (Device device in devices)
        {
            Console.WriteLine(device.GetStatusLine());
        }
    }

    private void AddTemperatureSensor()
    {
        string id = ReadText("Device ID: ");
        string name = ReadText("Name: ");
        string location = ReadText("Location: ");
        int battery = ReadInt("Battery level (0-100): ");
        double maxTemp = ReadDouble("Maximum temperature: ");

        _service.AddDevice(new TemperatureSensor(id, name, location, battery, maxTemp));
        Console.WriteLine("Temperature sensor added.");
    }

    private void AddMotionSensor()
    {
        string id = ReadText("Device ID: ");
        string name = ReadText("Name: ");
        string location = ReadText("Location: ");
        int battery = ReadInt("Battery level (0-100): ");
        int sensitivity = ReadInt("Sensitivity (1-10): ");

        _service.AddDevice(new MotionSensor(id, name, location, battery, sensitivity));
        Console.WriteLine("Motion sensor added.");
    }

    private void SearchDevices()
    {
        string keyword = ReadText("Search name: ");
        ViewDevices(_service.SearchByName(keyword));
    }

    private void RecordReading()
    {
        string id = ReadText("Device ID: ");
        double value = ReadDouble("Reading value: ");
        string unit = ReadText("Unit (C, %, motion): ");

        _service.RecordReading(id, value, unit);
        Console.WriteLine("Reading recorded.");
    }

    private void ViewReadings()
    {
        List<SensorReading> readings = _service.GetReadings();

        if (readings.Count == 0)
        {
            Console.WriteLine("No readings recorded.");
            return;
        }

        foreach (SensorReading reading in readings)
        {
            Console.WriteLine(reading);
        }
    }

    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Input cannot be empty.");
        }
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }

            Console.WriteLine("Please enter a whole number.");
        }
    }

    private double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (double.TryParse(Console.ReadLine(), out double value))
            {
                return value;
            }

            Console.WriteLine("Please enter a number.");
        }
    }
}