namespace CET2007IoTDeviceMonitor.Services
{
    public class Logger
    {
        private static Logger? _instance;
        private readonly string _filePath = "activity.log";

        private Logger() { }

        public static Logger Instance
        {
            get
            {
                _instance ??= new Logger();
                return _instance;
            }
        }

        public void Log(string message)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
            try
            {
                File.AppendAllText(_filePath, line + Environment.NewLine);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Log error: {ex.Message}");
            }
        }
    }
}