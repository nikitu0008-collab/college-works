using System;
using System.Collections.Generic;

namespace TaskManagerSimple
{
    public enum TaskStatus { NotStarted, InProgress, Completed }

    public interface INotifiable
    {
        void CheckNotification(DateTime now);
    }

    public abstract class Task : INotifiable
    {
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime Deadline { get; protected set; }
        public TaskStatus Status { get; protected set; }

        public Task(string title, string description, DateTime deadline)
        {
            if (string.IsNullOrEmpty(title))
                throw new Exception("Название не может быть пустым!");
            if (deadline <= DateTime.Now)
                throw new Exception("Дедлайн не может быть в прошлом!");

            Title = title;
            Description = description;
            Deadline = deadline;
            Status = TaskStatus.NotStarted;
        }

        public abstract void CheckNotification(DateTime now);

        public virtual void Complete()
        {
            Status = TaskStatus.Completed;
            Console.WriteLine($" Завершено: {Title}");
        }

        public override string ToString()
        {
            return $"[{Status}] {Title} (до {Deadline:dd.MM HH:mm})";
        }
    }

    public class SimpleTask : Task
    {
        public SimpleTask(string title, string description, DateTime deadline)
            : base(title, description, deadline) { }

        public override void CheckNotification(DateTime now)
        {
            if (Status == TaskStatus.Completed) return;

            if (now > Deadline)
                Console.WriteLine($" ПРОСРОЧЕНО: {Title}");
            else if ((Deadline - now).TotalHours <= 1)
                Console.WriteLine($" Скоро дедлайн: {Title}");
        }
    }

    public class RecurringTask : Task
    {
        public int RepeatDays { get; private set; }

        public RecurringTask(string title, string description, DateTime deadline, int repeatDays)
            : base(title, description, deadline)
        {
            RepeatDays = repeatDays;
        }

        public override void CheckNotification(DateTime now)
        {
            if (Status == TaskStatus.Completed) return;

            if (now > Deadline)
                Console.WriteLine($" ПОВТОР ПРОСРОЧЕН: {Title}");
        }

        public override void Complete()
        {
            base.Complete();
            Deadline = Deadline.AddDays(RepeatDays); 
            Status = TaskStatus.NotStarted;
            Console.WriteLine($" Следующий дедлайн: {Deadline:dd.MM}");
        }
    }

    public class ImportantTask : Task
    {
        private string _code;

        public ImportantTask(string title, string description, DateTime deadline, string code)
            : base(title, description, deadline)
        {
            _code = code;
        }

        public override void CheckNotification(DateTime now)
        {
            if (Status == TaskStatus.Completed) return;

            if (now > Deadline)
                Console.WriteLine($" ВАЖНО! СРОЧНО: {Title}");
            else if ((Deadline - now).TotalHours <= 24)
                Console.WriteLine($" ВНИМАНИЕ: {Title}");
        }

        public void CompleteWithCode(string inputCode)
        {
            if (inputCode != _code)
                throw new Exception("Неверный код!");
            base.Complete();
        }

        public override void Complete()
        {
            throw new Exception("Важную задачу нужно завершать с кодом!");
        }
    }

    public class TaskManager
    {
        private List<Task> tasks = new List<Task>();

        public void Add(Task task)
        {
            tasks.Add(task);
            Console.WriteLine($"+ Добавлено: {task.Title}");
        }

        public void CheckAll()
        {
            Console.WriteLine("\n--- Проверка уведомлений ---");
            foreach (var task in tasks)
            {
                task.CheckNotification(DateTime.Now);
            }
        }

        public void ShowAll()
        {
            Console.WriteLine("\n Мои задачи:");
            foreach (var task in tasks)
            {
                Console.WriteLine("  " + task);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var manager = new TaskManager();

            var t1 = new SimpleTask("Купить хлеб", "Хлеб, молоко", DateTime.Now.AddHours(2));
            var t2 = new RecurringTask("Полить цветы", "Каждые 3 дня", DateTime.Now.AddDays(1), 3);
            var t3 = new ImportantTask("Сдать проект", "Финальная версия", DateTime.Now.AddHours(5), "1234");

            manager.Add(t1);
            manager.Add(t2);
            manager.Add(t3);

            manager.ShowAll();
            manager.CheckAll();

            Console.WriteLine("\n--- Тест важной задачи ---");
            try
            {
                t3.Complete();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ожидание: {ex.Message}");
            }

            t3.CompleteWithCode("1234");

            Console.WriteLine("\n Готово! Нажмите Enter...");
            Console.ReadLine();
        }
    }
}