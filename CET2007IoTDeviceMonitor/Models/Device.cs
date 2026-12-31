namespace CET2007IoTDeviceMonitor.Models;

public abstract class Device
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Location { get; set; }
    public string Status { get; set; }
    public int BatteryLevel { get; set; }
    public double LastReading { get; set; }

    protected Device(string id, string name, string location, int batteryLevel)
    {
        Id = id;
        Name = name;
        Location = location;
        Status = "Online";
        BatteryLevel = batteryLevel;
        LastReading = 0;
    }

    public abstract string GetDeviceType();

    public virtual string GetStatusLine()
    {
        return $"{Id} | {Name} | {GetDeviceType()} | {Location} | {Status} | Battery {BatteryLevel}% | Reading {LastReading}";
    }

    public bool IsLowBattery()
    {
        return BatteryLevel < 20;
    }
}

public class TemperatureSensor : Device
{
    public double MaxTemperature { get; set; }

    public TemperatureSensor(string id, string name, string location, int batteryLevel, double maxTemperature)
        : base(id, name, location, batteryLevel)
    {
        MaxTemperature = maxTemperature;
    }

    public override string GetDeviceType() => "Temperature Sensor";
}

public class MotionSensor : Device
{
    public int Sensitivity { get; set; }

    public MotionSensor(string id, string name, string location, int batteryLevel, int sensitivity)
        : base(id, name, location, batteryLevel)
    {
        Sensitivity = sensitivity;
    }

    public override string GetDeviceType() => "Motion Sensor";
}