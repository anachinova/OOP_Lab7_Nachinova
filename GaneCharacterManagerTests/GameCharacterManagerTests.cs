using Lab7;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace Tests
{
    [TestClass]
    public class GameCharacterManagerTests
    {
        private GameCharacterManager manager;

        [TestInitialize]
        public void Setup()
        {
            manager = new GameCharacterManager();
        }

        [TestMethod]
        public void Add_ValidCharacter_IncreasesCount()
        {
            var character = new GameCharacter("Alex", CharacterClass.Warrior, 10, 100);

            manager.Add(character);

            Assert.AreEqual(1, manager.Count);
        }

        [TestMethod]
        public void Add_NullCharacter_ThrowsException()
        {
            try
            {
                manager.Add(null);
                Assert.Fail("Expected ArgumentNullException was not thrown");
            }
            catch (ArgumentNullException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void FindByName_ExistingCharacter_ReturnsCharacter()
        {
            var character = new GameCharacter("Tom", CharacterClass.Mage, 5, 80);
            manager.Add(character);

            var result = manager.FindByName("Tom");

            Assert.IsNotNull(result);
            Assert.AreEqual("Tom", result.Name);
        }

        [TestMethod]
        public void FindByName_NonExistingCharacter_ReturnsNull()
        {
            var result = manager.FindByName("Unknown");

            Assert.IsNull(result);
        }

        [TestMethod]
        public void RemoveByName_ExistingCharacter_RemovesCharacter()
        {
            manager.Add(new GameCharacter("Bob", CharacterClass.Archer, 7, 90));

            bool removed = manager.RemoveByName("Bob");

            Assert.IsTrue(removed);
            Assert.AreEqual(0, manager.Count);
        }

        [TestMethod]
        public void RemoveByName_NonExistingCharacter_ReturnsFalse()
        {
            bool removed = manager.RemoveByName("Nobody");

            Assert.IsFalse(removed);
        }

        [TestMethod]
        public void GetAll_ReturnsAllCharacters()
        {
            manager.Add(new GameCharacter("A", CharacterClass.Warrior, 1, 50));
            manager.Add(new GameCharacter("B", CharacterClass.Mage, 2, 60));

            var list = manager.GetAll();

            Assert.AreEqual(2, list.Count);
        }
    }
}

