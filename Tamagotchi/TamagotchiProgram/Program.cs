using Tamagotchi.TamagotchiProgram.Interfaces;
using Tamagotchi.TamagotchiProgram.Models;
using Tamagotchi.TamagotchiProgram.Services;
using Tamagotchi.TamagotchiProgram.Utils;
namespace Tamagotchi.TamagotchiProgram;

class Program 
{
    static void Main(string[] args)
    {
        var fileService = new FileService();
        var events = new EventService();
        var manager = new TamagotchiManager();

        var loadedPets = fileService.LoadAll();
        manager.LoadPets(loadedPets);

        foreach (var p in manager.AllPets)
            events.Subscribe(p);

        Pet? currentPet = null;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("==== TAMAGOTCHI ====");
            Console.WriteLine("1. Create new pet");
            Console.WriteLine("2. Select pet from saves");
            Console.WriteLine("3. Play with current pet");
            Console.WriteLine("4. Show all pets status");
            Console.WriteLine("0. Exit");

            Console.Write("\nYour choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    currentPet = CreateNewPet(events, manager, fileService);
                    break;

                case "2":
                    currentPet = ChoosePet(manager);
                    break;

                case "3":
                    if (currentPet != null)
                        GameLoop(currentPet, manager, fileService);
                    else
                    {
                        Console.WriteLine("No pet selected!");
                        Pause();
                    }
                    break;
                
                case "4":
                    ShowAllPetsStatus(manager);
                    break;


                case "0":
                    fileService.SaveAll(manager.AllPets);
                    return;

                default:
                    Console.WriteLine("Invalid option!");
                    Pause();
                    break;
            }
        }
    }
    
    static void ShowAllPetsStatus(TamagotchiManager manager)
    {
        Console.Clear();
        Console.WriteLine("==== ALL PETS STATUS ====\n");

        if (manager.AllPets.Count == 0)
        {
            Console.WriteLine("No pets available.");
            Pause();
            return;
        }

        foreach (var p in manager.AllPets)
        {
            bool alive = p.Health > 0;

            Console.ForegroundColor = alive ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"{p.Name} the {p.Type} — {(alive ? "Alive" : "Dead")}");
            Console.ResetColor();

            Console.WriteLine($"  Fullness : {p.Fullness}/100");
            Console.WriteLine($"  Happiness: {p.Happiness}/100");
            Console.WriteLine($"  Energy   : {p.Energy}/100");
            Console.WriteLine($"  Health   : {p.Health}/100\n");
        }

        Pause();
    }

    static Pet CreateNewPet(EventService events, TamagotchiManager manager, FileService fileService)
    {
        Console.Clear();
        Console.Write("Enter pet name: ");
        string? name = Console.ReadLine();

        Console.WriteLine("\nChoose type:");
        Console.WriteLine("1. Cat");
        Console.WriteLine("2. Dog");
        Console.WriteLine("3. Pig");
        Console.WriteLine("4. Slime");
        Console.Write("Your choice: ");

        string? type = Console.ReadLine();

        Pet pet = type switch
        {
            "1" => new Cat(name ?? "Cat"),
            "2" => new Dog(name ?? "Dog"),
            "3" => new Pig(name ?? "Pig"),
            "4" => new Slime(name ?? "Slime"),
            _   => new Cat(name ?? "Cat")
        };

        events.Subscribe(pet);
        manager.Add(pet);
        fileService.Save(pet);

        Console.WriteLine($"\nCreated new {pet.Type} named {pet.Name}!");
        Pause();

        return pet;
    }

    static Pet? ChoosePet(TamagotchiManager manager)
    {
        Console.Clear();
        Console.WriteLine("Select a pet:");

        if (manager.AllPets.Count == 0)
        {
            Console.WriteLine("No pets available.");
            Pause();
            return null;
        }

        for (int i = 0; i < manager.AllPets.Count; i++)
        {
            var p = manager.AllPets[i];
            Console.WriteLine($"{i + 1}. {p.Name} ({p.Type})");
        }

        Console.Write("\nEnter number: ");
        if (!int.TryParse(Console.ReadLine(), out int index) ||
            index < 1 || index > manager.AllPets.Count)
        {
            Console.WriteLine("Invalid choice!");
            Pause();
            return null;
        }

        return manager.AllPets[index - 1];
    }

static void GameLoop(Pet pet, TamagotchiManager manager, FileService fileService)
{
    IAction actions = pet;
    IStatus status = pet;

    var recordService = new RecordService();
    int bestSeconds = recordService.LoadRecord();

    DateTime startTime = DateTime.Now;
    DateTime lastUpdate = DateTime.Now;
    DateTime lastAction = DateTime.Now;

    int actionsCount = 0;

    while (!pet.IsDead)
    {
        if ((DateTime.Now - lastUpdate).TotalSeconds >= 1)
        {
            pet.UpdateStats();
            lastUpdate = DateTime.Now;

            int lifeSeconds = (int)(DateTime.Now - startTime).TotalSeconds;

            Console.Clear();
            DrawUI(status, pet, lifeSeconds, bestSeconds, actionsCount);
        }

        if ((DateTime.Now - lastAction).TotalSeconds >= 1 && Console.KeyAvailable)
        {
            ConsoleKey key = ReadLastKey();
            lastAction = DateTime.Now;

            switch (key)
            {
                case ConsoleKey.D1:
                    actions.Feed();
                    actionsCount++;
                    fileService.Save(pet);
                    break;

                case ConsoleKey.D2:
                    actions.Play();
                    actionsCount++;
                    fileService.Save(pet);
                    break;

                case ConsoleKey.D3:
                    actions.Sleep();
                    actionsCount++;
                    fileService.Save(pet);
                    break;

                case ConsoleKey.Q:
                    int totalLifeQuit = (int)(DateTime.Now - startTime).TotalSeconds;
                    if (totalLifeQuit > bestSeconds)
                        recordService.SaveRecord(totalLifeQuit);
                    return;
            }
        }
        
        Thread.Sleep(20);
    }

    Console.Clear();
    Console.WriteLine("\nYour pet has died. Game over.\n");

    int totalLife = (int)(DateTime.Now - startTime).TotalSeconds;
    if (totalLife > bestSeconds)
        recordService.SaveRecord(totalLife);

    fileService.Save(pet);

    Thread.Sleep(2500);
}

    static void DrawUI(IStatus status, Pet pet, int lifeSeconds, int bestSeconds, int actions)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(Art.Get(pet.Type));
        Console.ResetColor();

        status.ShowStatus();

        DrawBar("Fullness ", pet.Fullness, 100);
        DrawBar("Happiness", pet.Happiness, 100);
        DrawBar("Energy   ", pet.Energy, 100);
        DrawBar("Health   ", pet.Health, 100);

        Console.WriteLine($"\nLast random event: {pet.LastRandomEvent}");

        int right = 40;
        int top = 0;

        Console.SetCursorPosition(right, top);
        Console.WriteLine("+------------------+");
        Console.SetCursorPosition(right, top + 1);
        Console.WriteLine($"| LIFE:   {FormatTime(lifeSeconds),8} |");
        Console.SetCursorPosition(right, top + 2);
        Console.WriteLine($"| BEST:   {FormatTime(bestSeconds),8} |");
        Console.SetCursorPosition(right, top + 3);
        Console.WriteLine($"| ACTIONS:{actions,8} |");
        Console.SetCursorPosition(right, top + 4);
        Console.WriteLine("+------------------+");

        Console.SetCursorPosition(0, 15);
        Console.WriteLine("Press 1 - Feed, 2 - Play, 3 - Sleep, Q - quit game");
    }


    static string FormatTime(int seconds)
    {
        int m = seconds / 60;
        int s = seconds % 60;
        return $"{m:00}:{s:00}";
    }

    static void DrawBar(string name, int value, int max)
    {
        int length = 20;
        int filled = Math.Clamp((int)((double)value / max * length), 0, length);

        Console.Write($"{name}: [");

        for (int i = 0; i < length; i++)
        {
            Console.ForegroundColor = i < filled ? ConsoleColor.Green : ConsoleColor.DarkGray;
            Console.Write("█");
        }

        Console.ResetColor();
        Console.WriteLine($"] {value}/{max}");
    }

    static ConsoleKey ReadLastKey()
    {
        ConsoleKey last = Console.ReadKey(true).Key;

        while (Console.KeyAvailable)
            last = Console.ReadKey(true).Key;

        return last;
    }

    static void Pause()
    {
        Console.WriteLine("\nPress Enter...");
        Console.ReadLine();
    }
}
