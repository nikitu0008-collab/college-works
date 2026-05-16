using System;
using System.IO;

namespace LoggerSystem
{
    public enum LogLevel
    {
        Info = 0,
        Warning = 1,
        Error = 2
    }

    public abstract class Logger
    {
        private LogLevel _currentLevel;

        public void SetLevel(LogLevel level)
        {
            _currentLevel = level;
        }

        protected bool ShouldLog(LogLevel messageLevel)
        {
            return messageLevel >= _currentLevel;
        }

        protected string FormatMessage(string message, LogLevel level)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            return $"[{timestamp}] {level.ToString().ToUpper()}: {message}";
        }

        public abstract void Log(string message);

        public void Info(string message)
        {
            if (ShouldLog(LogLevel.Info))
                Log(FormatMessage(message, LogLevel.Info));
        }

        public void Warning(string message)
        {
            if (ShouldLog(LogLevel.Warning))
                Log(FormatMessage(message, LogLevel.Warning));
        }

        public void Error(string message)
        {
            if (ShouldLog(LogLevel.Error))
                Log(FormatMessage(message, LogLevel.Error));
        }
    }

    public class ConsoleLogger : Logger
    {
        public override void Log(string message)
        {
            Console.WriteLine(message);
        }
    }

    public class FileLogger : Logger
    {
        private readonly string _filePath;
        private readonly object _lockObj = new object();

        public FileLogger(string filePath)
        {
            _filePath = filePath;
        }

        public override void Log(string message)
        {
            lock (_lockObj)
                File.AppendAllText(_filePath, message + Environment.NewLine);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            var consoleLogger = new ConsoleLogger();
            consoleLogger.SetLevel(LogLevel.Warning);

            var fileLogger = new FileLogger("log.txt");
            fileLogger.SetLevel(LogLevel.Info);

            consoleLogger.Info("Информационное сообщение");    
            consoleLogger.Warning("Предупреждение в консоль");  
            consoleLogger.Error("Ошибка!");                      

            fileLogger.Info("Информация для файла");            
            fileLogger.Warning("Предупреждение");              
            fileLogger.Error("Ошибка в файле");              

            Console.WriteLine("\n--- Логи записаны в log.txt ---");
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}