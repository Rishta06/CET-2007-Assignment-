using CET2007IoTDeviceMonitor.Models;

namespace CET2007IoTDeviceMonitor.Services;

public interface IDeviceService
{
    void AddDevice(Device device);
    List<Device> GetAllDevices();
    Device? FindById(string id);
    List<Device> SearchByName(string keyword);
    void RecordReading(string deviceId, double value, string unit);
    List<SensorReading> GetReadings();
    List<Device> GetLowBatteryDevices();
}

public class DeviceService : IDeviceService
{
    private readonly List<Device> _devices = new();
    private readonly List<SensorReading> _readings = new();

    public void AddDevice(Device device)
    {
        if (FindById(device.Id) != null)
        {
            throw new InvalidOperationException($"Device {device.Id} already exists.");
        }

        _devices.Add(device);
    }

    public List<Device> GetAllDevices()
    {
        return _devices;
    }

    public Device? FindById(string id)
    {
        foreach (Device device in _devices)
        {
            if (device.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
            {
                return device;
            }
        }

        return null;
    }

    public List<Device> SearchByName(string keyword)
    {
        List<Device> results = new();

        foreach (Device device in _devices)
        {
            if (device.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(device);
            }
        }

        return results;
    }

    public void RecordReading(string deviceId, double value, string unit)
    {
        Device? device = FindById(deviceId);

        if (device == null)
        {
            throw new KeyNotFoundException($"Device {deviceId} was not found.");
        }

        device.LastReading = value;
        _readings.Add(new SensorReading(deviceId, value, unit));
    }

    public List<SensorReading> GetReadings()
    {
        return _readings;
    }

    public List<Device> GetLowBatteryDevices()
    {
        List<Device> results = new();

        foreach (Device device in _devices)
        {
            if (device.IsLowBattery())
            {
                results.Add(device);
            }
        }

        return results;
    }
}