namespace CET2007IoTDeviceMonitor.Models;

public class SensorReading
{
    public string DeviceId { get; set; }
    public double Value { get; set; }
    public string Unit { get; set; }
    public DateTime Timestamp { get; set; }

    public SensorReading(string deviceId, double value, string unit)
    {
        DeviceId = deviceId;
        Value = value;
        Unit = unit;
        Timestamp = DateTime.Now;
    }

    public override string ToString()
    {
        return $"{Timestamp:yyyy-MM-dd HH:mm} | {DeviceId} | {Value} {Unit}";
    }
}