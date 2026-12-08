using System;

namespace SalarySingletonLibrary
{
    public class Logger
    {
        private static Logger _instance;
        private static readonly object _lock = new object();

        // Посилання на DocumentSaver 
        private readonly DocumentSaver _documentSaver;
        private const string LogFileName = "system_log.txt";

        private Logger()
        {
            _documentSaver = DocumentSaver.GetInstance();
        }

        public static Logger GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Logger();
                    }
                }
            }
            return _instance;
        }

        public void Log(string action)
        {
            string record = $"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {action}";
            _documentSaver.AppendToFile(LogFileName, record);
        }

        public string GetAllLogs()
        {
            return _documentSaver.ReadFile(LogFileName);
        }
    }
}