namespace Tamagotchi.TamagotchiProgram.Models;

public class Slime : Pet
{
    public Slime(string name)
    {
        Name = name;
        Type = "Slime";
        Fullness = 10;
        Happiness = 40;
        Energy = 100;
        Health = 80;
        LastUpdated = DateTime.Now;
    }

    public override void Feed()
    {
        Fullness += 10;
    }

    public override void Play()
    {
        Happiness += 10;
        Energy -= 2;
    }

    public override void Sleep()
    {
        Energy += 20;
        Fullness -= 10;
    }

    public override void UpdateStats()
    {
        base.UpdateStats();
        Fullness -= 2;
        Happiness -= 2;
        Energy -= 2;
        ClampStats();
    }

    protected override void ApplyRandomEvent()
    {
        int roll = rnd.Next(4);
        string msg = roll switch
        {
            0 => $"{Name} evaporated (-5 fullness)",
            1 => $"{Name} split briefly (-10 happiness)",
            2 => $"{Name} lost mass (-10 energy)",
            _ => $"{Name} absorbed moisture (+5 health)"
        };

        switch (roll)
        {
            case 0: Fullness -= 5; break;
            case 1: Happiness -= 10; break;
            case 2: Energy -= 10; break;
            case 3: Health += 5; break;
        }

        ClampStats();

        SetRandomEventMessage(msg);
        RaiseEvent(msg);
    }
}