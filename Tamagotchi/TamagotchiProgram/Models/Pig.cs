namespace Tamagotchi.TamagotchiProgram.Models;

public class Pig : Pet
{
    public Pig(string name)
    {
        Name = name;
        Type = "Pig";
        Fullness = 30;
        Happiness = 60;
        Energy = 50;
        Health = 90;
        LastUpdated = DateTime.Now;
    }

    public override void Feed()
    {
        Fullness += 10;
    }

    public override void Play()
    {
        Happiness += 15;
        Energy -= 5;
    }

    public override void Sleep()
    {
        Energy += 50;
        Fullness -= 15;
    }

    public override void UpdateStats()
    {
        base.UpdateStats();
        Fullness -= 4;
        if (Fullness < 20)
        {
            Happiness -= 2;
            Health -= 2;
        }
        ClampStats();
    }

    protected override void ApplyRandomEvent()
    {
        int roll = rnd.Next(4);
        string msg = roll switch
        {
            0 => $"{Name} raided the food storage (-25 fullness)",
            1 => $"{Name} got sad (-10 happiness)",
            2 => $"{Name} overplayed (-10 energy)",
            _ => $"{Name} found leftovers (+10 fullness)"
        };

        switch (roll)
        {
            case 0: Fullness -= 25; break;
            case 1: Happiness -= 10; break;
            case 2: Energy -= 10; break;
            case 3: Fullness += 10; break;
        }

        ClampStats();
        SetRandomEventMessage(msg);
    }
}