using CET2007IoTDeviceMonitor.Models;
using CET2007IoTDeviceMonitor.Services;
using CET2007IoTDeviceMonitor.UI;

DeviceService service = new DeviceService();

service.AddDevice(new TemperatureSensor("DEV001", "Living Room Temperature", "Living Room", 86, 30));
service.AddDevice(new TemperatureSensor("DEV002", "Kitchen Temperature", "Kitchen", 18, 35));
service.AddDevice(new MotionSensor("DEV003", "Front Door Motion", "Entrance", 72, 8));
service.AddDevice(new MotionSensor("DEV004", "Garage Motion", "Garage", 64, 6));

service.RecordReading("DEV001", 24.5, "C");
service.RecordReading("DEV003", 1, "motion");

ConsoleUI ui = new ConsoleUI(service);
ui.Run();