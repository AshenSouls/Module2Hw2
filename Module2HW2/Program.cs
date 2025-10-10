using System;

    //1. Логи
class Program
{
    // Общий метод для логов
    public static void Log(string level, string message)
    {
        Console.WriteLine($"{level}: {message}");
    }

    // Используем наш параметризованный метод в конкретных логах
    public static void LogError(string message) => Log("ERROR", message);
    public static void LogWarning(string message) => Log("WARNING", message);
    public static void LogInfo(string message) => Log("INFO", message);

    //2. Вынес подключение в отдельный класс
public static class Config
//Вынесли подключение в отдельное место, чтобы не дублировать строку множество раз
{
    public const string ConnectionString = "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
}

public class DatabaseService
{
    public void Connect()
    {
        string connectionString = Config.ConnectionString;
        // Логика подключения к базе данных
        Console.WriteLine($"Connecting to database with: {connectionString}");
    }
}

public class LoggingService
{
    public void Log(string message)
    {
        string connectionString = Config.ConnectionString;
        // Логика записи лога в базу данных
        Console.WriteLine($"Logging '{message}' to database with: {connectionString}");
    }
}

    //3. Убрали ненужные вложенные условия и упростили логику
    public static void ProcessNumbers(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
        {
            return;
        }

        foreach (var number in numbers)
        {
            if (number > 0)
            {
                Console.WriteLine(number);
            }
        }

        //4.
    
    }

    //4. Убрали неуместный LINQ и реализовали простую логику
    public static void PrintPositiveNumbers(int[] numbers)
    {
        if (numbers == null) return;
        foreach (var number in numbers)
        {
            if (number > 0)
            {
                Console.WriteLine(number);
            }
        }
    }

    //5. Без лишних исключений, просто возращает результат конкретный, учитывая возможный 0
    public static int Divide(int a, int b)
    {
        if (b == 0) return 0;
        return a / b;
    }
    //6. Убрали то, что сейчас не нужно, оставили самое важное
    public class User
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        // Убрали Address, SaveToDatabase, SendEmail, PrintAddressLabel — добавим только если понадобится
    }

    //7. Ненужные настройки, тот же принцип
public class FileReader
{
    public string ReadFile(string filePath)
    {
        
        return "file content";
    }
}

    //8. Опять всё тоже самое :)
public class ReportGenerator
{
    public void GeneratePdfReport()
    {
        Console.WriteLine("Generating PDF report");
    }
}

    static void Main(string[] args)
    {
        //1. Для логов проверка
        LogError("Error");
        LogWarning("Warning");
        LogInfo("Info");

        //2. Тесты для сервисов
        DatabaseService db = new DatabaseService();
        db.Connect();

        LoggingService logSvc = new LoggingService();
        logSvc.Log("Test log message");

        //3. Тест для вложенных условий
        int[] testNumbers = { -1, 0, 1, 2, -3 };
        ProcessNumbers(testNumbers);

        //4. Тест для LINQ
        PrintPositiveNumbers(testNumbers);

        //5. Тест для исключений
        Console.WriteLine($"Divide(20, 2) = {Divide(20, 2)}");
        Console.WriteLine($"Divide(10, 0) = {Divide(10, 0)}");

        //6. Тест для YAGNI User
        User user = new User { Name = "Mutylov", Email = "mutylov@example.com" };
        Console.WriteLine($"User: {user.Name}, {user.Email}");

        //7. Тест для YAGNI FileReader
        FileReader reader = new FileReader();
        string content = reader.ReadFile("test.txt");
        Console.WriteLine($"File content: {content}");

        //8. Тест для YAGNI ReportGenerator
        ReportGenerator generator = new ReportGenerator();
        generator.GeneratePdfReport();
    }

}

