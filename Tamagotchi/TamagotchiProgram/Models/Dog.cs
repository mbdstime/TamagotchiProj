namespace Tamagotchi.TamagotchiProgram.Models;

public class Dog : Pet
{
    public Dog(string name)
    {
        Name = name;
        Type = "Dog";
        Fullness = 40;
        Happiness = 90;
        Energy = 70;
        Health = 95;
        LastUpdated = DateTime.Now;
    }

    public override void Feed()
    {
        Fullness += 20;
    }

    public override void Play()
    {
        Happiness += 15;
        Energy -= 15;
    }

    public override void Sleep()
    {
        Energy += 40;
        Fullness -= 20;
    }

    public override void UpdateStats()
    {
        base.UpdateStats();
        Fullness -= 2;
        Happiness -= 1;
        Energy -= 3;
        ClampStats();
    }

    protected override void ApplyRandomEvent()
    {
        int roll = rnd.Next(4);
        string msg = roll switch
        {
            0 => $"{Name} ran in circles (-20 energy)",
            1 => $"{Name} felt lonely (-15 happiness)",
            2 => $"{Name} ate trash (-15 fullness)",
            _ => $"{Name} saw a butterfly (+10 happiness)"
        };

        switch (roll)
        {
            case 0: Energy -= 20; break;
            case 1: Happiness -= 15; break;
            case 2: Fullness -= 15; break;
            case 3: Happiness += 10; break;
        }

        ClampStats();
        SetRandomEventMessage(msg);
    }
}