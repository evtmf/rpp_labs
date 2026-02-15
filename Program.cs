Console.WriteLine("Привет! Это моя первая лаба на C#");

// Проверяем, передали ли мы что-то при запуске
if (args.Length > 0)
{
    Console.WriteLine($"Ого, ты передал аргумент: {args[0]}");
}
else
{
    Console.WriteLine("Аргументов нет. Попробуй запустить так: dotnet run -- Текст");
}