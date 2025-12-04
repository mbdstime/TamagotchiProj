using Xunit;
using Tamagotchi.TamagotchiProgram.Models;
using Tamagotchi.TamagotchiProgram.Services;

namespace Tamagotchi.Tests
{
    public class FileServiceTests
    {
        [Fact]
        public void Save_And_LoadAll_WorksCorrectly()
        {
            var fileService = new FileService();
            var cat = new Cat("TestCat");
            cat.Fullness = 77;
            cat.Happiness = 66;

            fileService.Save(cat);

            List<Pet> loaded = fileService.LoadAll();

            Assert.Contains(loaded, p => p.Name == "TestCat");
            var restored = loaded.First(p => p.Name == "TestCat");

            Assert.Equal(77, restored.Fullness);
            Assert.Equal(66, restored.Happiness);
            Assert.Equal("Cat", restored.Type);
        }

        [Fact]
        public void SaveAll_CreatesMultipleFiles()
        {
            var fileService = new FileService();

            var pets = new List<Pet>()
            {
                new Dog("D1"),
                new Pig("P1"),
                new Slime("S1")
            };

            fileService.SaveAll(pets);

            var loaded = fileService.LoadAll();

            Assert.True(loaded.Any(p => p.Name == "D1"));
            Assert.True(loaded.Any(p => p.Name == "P1"));
            Assert.True(loaded.Any(p => p.Name == "S1"));
        }
    }
}