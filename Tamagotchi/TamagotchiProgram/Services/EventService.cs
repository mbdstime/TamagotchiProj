using Tamagotchi.TamagotchiProgram.Models;

namespace Tamagotchi.TamagotchiProgram.Services;

public class EventService
{
    private readonly string _logFolder = "Logs";
    private readonly string _logPath;

    public EventService()
    {
        if (!Directory.Exists(_logFolder))
            Directory.CreateDirectory(_logFolder);

        _logPath = Path.Combine(_logFolder, "events.log");
    }

    public void Subscribe(Pet pet)
    {
        pet.OnStatusChanged += LogRandomEvent;
    }

    private void LogRandomEvent(string message)
    {
        File.AppendAllText(_logPath, $"{DateTime.Now:HH:mm:ss} — {message}\n");
    }
}