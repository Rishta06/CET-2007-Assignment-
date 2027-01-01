using CET2007IoTDeviceMonitor.Models;

namespace CET2007IoTDeviceMonitor.Services
{
    public interface IDeviceService
    {
        void AddDevice(Device device);
        List<Device> GetAllDevices();
        Device? FindById(string id);
        List<Device> SearchByName(string text);
        void RecordReading(string deviceId, double value, string unit);
        List<SensorReading> GetReadings();
        List<Device> GetLowBatteryDevices();
        List<Device> SortByBattery();
        List<Device> SortByName();
    }

    public class DeviceService : IDeviceService
    {
        private readonly List<Device> _devices = new();
        private readonly List<SensorReading> _readings = new();

        public void AddDevice(Device device)
        {
            if (device.BatteryLevel < 0 || device.BatteryLevel > 100)
                throw new ArgumentOutOfRangeException(
                    nameof(device.BatteryLevel),
                    "Battery level must be between 0 and 100.");

            if (FindById(device.Id) != null)
                throw new InvalidOperationException("Device ID already exists.");

            _devices.Add(device);
            Logger.Instance.Log($"Device added: {device.Id} {device.Name}");
        }

        public List<Device> GetAllDevices() => _devices;

        public Device? FindById(string id)
        {
            foreach (var device in _devices)
                if (device.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
                    return device;
            return null;
        }

        public List<Device> SearchByName(string text)
        {
            var results = new List<Device>();
            foreach (var device in _devices)
                if (device.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
                    results.Add(device);
            return results;
        }

        public void RecordReading(string deviceId, double value, string unit)
        {
            var device = FindById(deviceId)
                ?? throw new KeyNotFoundException("Device not found.");

            device.LastReading = value;
            _readings.Add(new SensorReading(deviceId, value, unit));
            Logger.Instance.Log($"Reading recorded: {deviceId} {value} {unit}");
        }

        public List<SensorReading> GetReadings() => _readings;

        public List<Device> GetLowBatteryDevices()
        {
            var results = new List<Device>();
            foreach (var device in _devices)
                if (device.IsLowBattery()) results.Add(device);
            return results;
        }

        // Manual bubble sort, lowest battery first
        public List<Device> SortByBattery()
        {
            var sorted = new List<Device>(_devices);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - i - 1; j++)
                {
                    if (sorted[j].BatteryLevel > sorted[j + 1].BatteryLevel)
                    {
                        var temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }

            return sorted;
        }

        // Built-in sort by name
        public List<Device> SortByName()
        {
            var sorted = new List<Device>(_devices);
            sorted.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            return sorted;
        }
    }
}