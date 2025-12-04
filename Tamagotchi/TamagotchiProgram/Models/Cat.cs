namespace Tamagotchi.TamagotchiProgram.Models;

public class Cat : Pet
{
    public Cat(string name)
    {
        Name = name;
        Type = "Cat";
        Fullness = 30;
        Happiness = 80;
        Energy = 60;
        Health = 100;
        LastUpdated = DateTime.Now;
    }

    public override void Feed()
    {
        Fullness += 15;
    }

    public override void Play()
    {
        Happiness += 10;
        Energy -= 10;
    }

    public override void Sleep()
    {
        Energy += 30;
        Fullness -= 5;
    }

    public override void UpdateStats()
    {
        base.UpdateStats();

        Fullness -= 1;
        Happiness -= 3;
        Energy -= 2;

        ClampStats();
    }

    protected override void ApplyRandomEvent()
    {
        int roll = rnd.Next(4);
        string msg = roll switch
        {
            0 => $"{Name} got offended (-20 happiness)",
            1 => $"{Name} chased a bug (-15 energy)",
            2 => $"{Name} coughed a hairball (-10 fullness)",
            _ => $"{Name} found a warm place (+10 happiness)"
        };

        switch (roll)
        {
            case 0: Happiness -= 20; break;
            case 1: Energy -= 15; break;
            case 2: Fullness -= 10; break;
            case 3: Happiness += 10; break;
        }

        ClampStats();
        SetRandomEventMessage(msg);
    }
}