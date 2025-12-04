using Tamagotchi.TamagotchiProgram.Models;

namespace Tamagotchi.TamagotchiProgram.Services;

public class TamagotchiManager
{
    public List<Pet> AllPets { get; private set; } = new();

    public void Add(Pet pet)
    {
        if (!AllPets.Contains(pet))
            AllPets.Add(pet);
    }
    
    public void LoadPets(IEnumerable<Pet> pets)
    {
        AllPets = pets.ToList();
    }
}