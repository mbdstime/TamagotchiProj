using System.Text.Json;
using Tamagotchi.TamagotchiProgram.Models;
using Tamagotchi.TamagotchiProgram.Utils;

namespace Tamagotchi.TamagotchiProgram.Services
{
    public class FileService
    {
        private readonly string _saveFolder = "Saves";

        public FileService()
        {
            if (!Directory.Exists(_saveFolder))
                Directory.CreateDirectory(_saveFolder);
        }

        private string PetPath(string name) =>
            Path.Combine(_saveFolder, $"{name}.json");

        public void Save(Pet pet)
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    pet,
                    new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(PetPath(pet.Name), json);
            }
            catch (Exception ex)    
            {
                Logger.LogError($"Failed to save pet '{pet.Name}'", ex);
                throw new FileServiceException($"Serialization failed for pet '{pet.Name}'", ex);
            }
        }

        public List<Pet> LoadAll()
        {
            var pets = new List<Pet>();

            foreach (var file in Directory.GetFiles(_saveFolder, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);

                    using JsonDocument doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    string type = root.GetProperty("Type").GetString()!;
                    string name = root.GetProperty("Name").GetString()!;

                    Pet? pet = type switch
                    {
                        "Cat" => new Cat(name),
                        "Dog" => new Dog(name),
                        "Pig" => new Pig(name),
                        "Slime" => new Slime(name),
                        _ => null
                    };

                    if (pet == null) continue;

                    pet.Fullness = root.GetProperty("Fullness").GetInt32();
                    pet.Happiness = root.GetProperty("Happiness").GetInt32();
                    pet.Health = root.GetProperty("Health").GetInt32();
                    pet.Energy = root.GetProperty("Energy").GetInt32();
                    pet.LastRandomEvent = root.GetProperty("LastRandomEvent").GetString()!;
                    pet.LastUpdated = root.GetProperty("LastUpdated").GetDateTime();

                    pets.Add(pet);
                }
                catch (Exception ex)
                {
                    Logger.LogError($"Failed to load pet from file '{file}'", ex);
                    throw new FileServiceException($"Deserialization failed for '{file}'", ex);
                }
            }

            return pets;
        }

        public void SaveAll(IEnumerable<Pet> pets)
        {
            foreach (var p in pets)
                Save(p);
        }
    }
}
