using Xunit;
using Tamagotchi.TamagotchiProgram.Models;

namespace Tamagotchi.Tests
{
    public class TamagotchiTests
    {
        [Fact]
        public void Feed_IncreasesFullness()
        {
            var cat = new Cat("Murka");
            cat.Fullness = 50;

            cat.Feed();

            Assert.Equal(65, cat.Fullness);
        }

        [Fact]
        public void Play_DecreasesEnergy_IncreasesHappiness()
        {
            var dog = new Dog("Rex");
            dog.Energy = 50;
            dog.Happiness = 30;

            dog.Play();

            Assert.Equal(35, dog.Energy);
            Assert.Equal(45, dog.Happiness);
        }

        [Fact]
        public void Sleep_IncreasesEnergy()
        {
            var pig = new Pig("Pumba");
            pig.Energy = 30;

            pig.Sleep();

            Assert.True(pig.Energy > 30);
        }

        [Fact]
        public void UpdateStats_ReducesMainStats()
        {
            var slime = new Slime("Goo");
            slime.Fullness = 50;
            slime.Happiness = 50;
            slime.Energy = 50;

            slime.LastUpdated = DateTime.Now.AddSeconds(-3);

            slime.UpdateStats();

            Assert.True(slime.Fullness < 50);
            Assert.True(slime.Happiness < 50);
            Assert.True(slime.Energy < 50);
        }
    }
}