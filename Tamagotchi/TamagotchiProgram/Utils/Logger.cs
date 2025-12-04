namespace Tamagotchi.TamagotchiProgram.Utils
{
    public static class Logger
    {
        private static readonly string _logPath = "error.log";

        public static void LogError(string message, Exception ex)
        {
            string text =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {message}\n" +
                $"   → {ex.GetType().Name}: {ex.Message}\n\n";

            File.AppendAllText(_logPath, text);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}