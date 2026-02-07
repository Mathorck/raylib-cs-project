using Raylib_cs_project.Enums;

namespace Raylib_cs_project.Utils;

public static class Logger
{
    private static readonly Lock Lock = new Lock();
    public static LogLevel LogLevel { get; set; } = LogLevel.Info;
    
    public static void Log(LogLevel level, string message, Exception? ex = null)
    {
        if (level < LogLevel)
            return;
        
        var levelString = Enum.GetName(level)?.ToUpper();
        var consoleColor = (level) switch
        {
            LogLevel.Error => ConsoleColor.Red,
            LogLevel.Warning => ConsoleColor.Yellow,
            _ => ConsoleColor.White
        };

        lock (Lock)
        {
            Console.ForegroundColor = consoleColor;
            if (ex is null)
                Console.WriteLine($"{levelString}: {message}");
            else
            {
                Console.WriteLine($"{levelString}: {message}: {ex}");
            }
            
            Console.ResetColor();
        }
    }
    
    public static void Error(string message, Exception? ex = null) => Log(LogLevel.Error, message, ex);
    public static void Warning(string message) => Log(LogLevel.Warning, message);
    public static void Info(string message) => Log(LogLevel.Info, message);
    public static void Debug(string message) => Log(LogLevel.Debug, message);
    public static void Trace(string message) => Log(LogLevel.Trace, message);
}