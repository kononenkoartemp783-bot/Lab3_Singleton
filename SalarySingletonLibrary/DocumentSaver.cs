using System;
using System.IO;

namespace SalarySingletonLibrary
{
    public class DocumentSaver
    {
        private static DocumentSaver _instance;
        private static readonly object _lock = new object();

        public string StorageFolder { get; private set; }

        private DocumentSaver()
        {
            StorageFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SalaryDocuments");
            if (!Directory.Exists(StorageFolder))
            {
                Directory.CreateDirectory(StorageFolder);
            }
        }

        public static DocumentSaver GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new DocumentSaver();
                    }
                }
            }
            return _instance;
        }

        public void AppendToFile(string fileName, string text)
        {
            string fullPath = Path.Combine(StorageFolder, fileName);
            File.AppendAllText(fullPath, text + Environment.NewLine);
        }

        public void SaveReport(string fileName, string content)
        {
            string fullPath = Path.Combine(StorageFolder, fileName);
            File.WriteAllText(fullPath, content);
        }

        public string ReadFile(string fileName)
        {
            string fullPath = Path.Combine(StorageFolder, fileName);
            if (File.Exists(fullPath))
            {
                return File.ReadAllText(fullPath);
            }
            return "Файл ще не створено.";
        }
    }
}