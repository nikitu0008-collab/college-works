using System;
using System.IO;

class SimpleFileManager
{
    private static string currentPath = Directory.GetCurrentDirectory();

    static void Main(string[] args)
    {
        Console.Title = "Простой файловый менеджер";
        while (true)
        {
            Console.Clear();
            DisplayMenu();

            string? input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                continue;
            }

            switch (input)
            {
                case "1":
                    ListContents();
                    break;
                case "2":
                    ChangeDirectory();
                    break;
                case "3":
                    ViewFileContent();
                    break;
                case "4":
                    GoToParentDirectory();
                    break;
                case "5":
                    Console.WriteLine("\nВыход из программы...");
                    return;
                default:
                    Console.WriteLine("\nНеверный ввод. Пожалуйста, выберите пункт от 1 до 5.");
                    break;
            }
        }
    }

    static void DisplayMenu()
    {
        Console.BackgroundColor = ConsoleColor.Blue;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($" ТЕКУЩИЙ ПУТЬ: {currentPath} ");
        Console.ResetColor();
        Console.WriteLine("\n\n");

        Console.WriteLine("1. Показать содержимое текущей папки");
        Console.WriteLine("2. Перейти в выбранную папку");
        Console.WriteLine("3. Прочитать содержимое файла");
        Console.WriteLine("4. Перейти на уровень выше");
        Console.WriteLine("5. Выход\n");
        Console.Write("Выберите действие: ");
    }

    static void ListContents()
    {
        try
        {
            string[] directories = Directory.GetDirectories(currentPath);
            string[] files = Directory.GetFiles(currentPath);
            
            Console.Clear();
            Console.WriteLine($"Содержимое папки: {currentPath}\n");
            Console.WriteLine("=== ПАПКИ ===");
            foreach (string dir in directories)
            {
                Console.WriteLine($" {Path.GetFileName(dir)}");
            }
            
            Console.WriteLine("\n=== ФАЙЛЫ ===");
            foreach (string file in files)
            {
                Console.WriteLine($" {Path.GetFileName(file)}");
            }
            
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("\nНет доступа к этой папке.");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("\nПапка не найдена.");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    static void ChangeDirectory()
    {
        Console.Clear();
        Console.WriteLine($"Текущий путь: {currentPath}");
        Console.Write("Введите имя папки для перехода: ");
        string? folderName = Console.ReadLine();
        
        if (string.IsNullOrEmpty(folderName))
        {
            Console.WriteLine("Имя папки не может быть пустым.");
            Console.ReadKey();
            return;
        }

        try
        {
            string newPath;
            // Если введён абсолютный путь
            if (Path.IsPathRooted(folderName))
            {
                newPath = folderName;
            }
            else
            {
                newPath = Path.Combine(currentPath, folderName);
            }

            if (Directory.Exists(newPath))
            {
                currentPath = newPath;
                Console.WriteLine($"\nПереход выполнен в: {currentPath}");
            }
            else
            {
                Console.WriteLine($"\nПапка '{folderName}' не существует.");
                // Проверяем, может быть это файл
                if (File.Exists(newPath))
                {
                    Console.WriteLine($"'{folderName}' является файлом. Для просмотра содержимого используйте пункт 3.");
                }
            }
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ReadKey();
        }
    }

    static void ViewFileContent()
    {
        Console.Clear();
        Console.WriteLine($"Текущий путь: {currentPath}");
        Console.Write("Введите имя файла для просмотра: ");
        string? fileName = Console.ReadLine();

        if (string.IsNullOrEmpty(fileName))
        {
            Console.WriteLine("Имя файла не может быть пустым.");
            Console.ReadKey();
            return;
        }

        try
        {
            string fullPath = Path.Combine(currentPath, fileName);
            if (File.Exists(fullPath))
            {
                string content = File.ReadAllText(fullPath);
                Console.Clear();
                Console.WriteLine($"Содержимое файла: {Path.GetFileName(fullPath)}\n");
                Console.WriteLine("================================================");
                Console.WriteLine(content);
                Console.WriteLine("================================================");
            }
            else
            {
                Console.WriteLine($"\nФайл '{fileName}' не существует.");
            }
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("\nНет доступа к этому файлу.");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка при чтении файла: {ex.Message}");
            Console.ReadKey();
        }
    }

    static void GoToParentDirectory()
    {
        try
        {
            DirectoryInfo? parentDir = Directory.GetParent(currentPath);
            if (parentDir != null)
            {
                currentPath = parentDir.FullName;
                Console.WriteLine($"\nПереход в родительскую папку: {currentPath}");
            }
            else
            {
                Console.WriteLine("\nВы уже находитесь в корневой папке.");
            }
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка: {ex.Message}");
            Console.ReadKey();
        }
    }
}