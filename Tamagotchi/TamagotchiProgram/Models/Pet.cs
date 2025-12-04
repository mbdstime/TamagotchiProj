using Tamagotchi.TamagotchiProgram.Interfaces;

namespace Tamagotchi.TamagotchiProgram.Models;

public abstract class Pet : IAction, IStatus
{
    public string Name { get; set; }
    public string Type { get; protected set; }

    public bool IsDead => Health <= 0;

    public int Fullness { get; set; }
    public int Happiness { get; set; }
    public int Health { get; set; }
    public int Energy { get; set; }

    public string LastRandomEvent { get; set; } = "No events yet.";
    
    protected readonly Random rnd = new();
    public DateTime LastUpdated { get; set; } = DateTime.Now;

    public delegate void StatusChangedHandler(string msg);
    public event StatusChangedHandler? OnStatusChanged;

    protected void RaiseEvent(string msg) =>
        OnStatusChanged?.Invoke(msg);

    public abstract void Feed();
    public abstract void Play();
    public abstract void Sleep();

    public virtual void ShowStatus()
    {
        Console.WriteLine(
            $"[{Type}] {Name}: F{Fullness} H{Happiness} HP{Health} E{Energy}"
        );
    }

    public virtual void UpdateStats()
    {
        if (IsDead) return; 

        double seconds = (DateTime.Now - LastUpdated).TotalSeconds;
        if (seconds < 1) return;

        Fullness -= (int)(1 * seconds);
        Happiness -= (int)(1 * seconds);
        Energy -= (int)(1 * seconds);

        if (Fullness < 20) Health--;
        if (Happiness < 20) Health--;
        if (Energy < 10) Health--;

        ClampStats();

        TryRandomEvent();

        LastUpdated = DateTime.Now;

        if (Health <= 0)
            SetRandomEventMessage($"{Name} has died...");
    }


    protected void ClampStats()
    {
        Fullness = Math.Clamp(Fullness, 0, 100);
        Happiness = Math.Clamp(Happiness, 0, 100);
        Health = Math.Clamp(Health, 0, 100);
        Energy = Math.Clamp(Energy, 0, 100);
    }

    public void TryRandomEvent()
    {
        if (rnd.Next(0, 100) < 90) return;
        ApplyRandomEvent();
    }

    protected abstract void ApplyRandomEvent();

    protected void SetRandomEventMessage(string msg)
    {
        LastRandomEvent = msg;
        RaiseEvent(msg);
    }
}
