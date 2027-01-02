using CET2007IoTDeviceMonitor.Models;
using CET2007IoTDeviceMonitor.Services;

namespace CET2007IoTDeviceMonitor.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void AddDevice_ValidDevice_AddsToList()
        {
            var service = new DeviceService();
            service.AddDevice(new TemperatureSensor(
                "DEV001", "Living Room Temperature", "Living Room", 86, 30));
            Assert.Single(service.GetAllDevices());
        }

        [Fact]
        public void AddDevice_DuplicateId_ThrowsException()
        {
            var service = new DeviceService();
            service.AddDevice(new TemperatureSensor(
                "DEV001", "Sensor One", "Kitchen", 80, 30));
            Assert.Throws<InvalidOperationException>(() =>
                service.AddDevice(new MotionSensor(
                    "DEV001", "Sensor Two", "Door", 70, 5)));
        }

        [Fact]
        public void AddDevice_BatteryOver100_ThrowsException()
        {
            var service = new DeviceService();
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                service.AddDevice(new TemperatureSensor(
                    "DEV002", "Bad Sensor", "Garage", 212, 30)));
        }

        [Fact]
        public void SearchByName_PartialText_FindsDevice()
        {
            var service = new DeviceService();
            service.AddDevice(new TemperatureSensor(
                "DEV001", "Kitchen Temperature", "Kitchen", 80, 30));
            service.AddDevice(new MotionSensor(
                "DEV002", "Front Door Motion", "Entrance", 70, 5));
            var results = service.SearchByName("kitchen");
            Assert.Single(results);
            Assert.Equal("DEV001", results[0].Id);
        }

        [Fact]
        public void RecordReading_ValidDevice_UpdatesLastReading()
        {
            var service = new DeviceService();
            service.AddDevice(new TemperatureSensor(
                "DEV001", "Living Room Temperature", "Living Room", 86, 30));
            service.RecordReading("DEV001", 24.5, "C");
            var device = service.FindById("DEV001");
            Assert.NotNull(device);
            Assert.Equal(24.5, device!.LastReading);
            Assert.Single(service.GetReadings());
        }

        [Fact]
        public void SortByBattery_LowestFirst()
        {
            var service = new DeviceService();
            service.AddDevice(new TemperatureSensor(
                "DEV001", "Sensor One", "Kitchen", 86, 30));
            service.AddDevice(new MotionSensor(
                "DEV002", "Sensor Two", "Door", 18, 5));
            var sorted = service.SortByBattery();
            Assert.Equal("DEV002", sorted[0].Id);
            Assert.Equal("DEV001", sorted[1].Id);
        }
    }
}