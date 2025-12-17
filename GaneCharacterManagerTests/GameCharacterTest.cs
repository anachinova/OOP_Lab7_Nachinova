using Lab7;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace GameCharacterTest
{
    [TestClass]
    public class GameCharacterTest
    {
        private GameCharacter character;

        [TestInitialize]
        public void Setup()
        {
            character = new GameCharacter("Alex", CharacterClass.Warrior, 10, 100);
        }

        [TestCleanup]
        public void Cleanup()
        {
            character = null;
        }

        [TestMethod]
        public void Name_Set_ValidValue()
        {
            character.Name = "Tom";
            Assert.AreEqual("Tom", character.Name);
        }

        [TestMethod]
        public void Name_Set_Empty_ThrowsException()
        {
            try
            {
                character.Name = "";
                Assert.Fail("Exception was not thrown");
            }
            catch (ArgumentException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void Health_Set_ValidValue()
        {
            character.Health = 80;
            Assert.AreEqual(80, character.Health);
        }

        [TestMethod]
        public void Health_Set_Negative_ThrowsException()
        {
            try
            {
                character.Health = -10;
                Assert.Fail("Exception was not thrown");
            }
            catch (ArgumentOutOfRangeException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void Static_Counter_Increments()
        {
            int before = GameCharacter.Counter;
            var temp = new GameCharacter("Bob", CharacterClass.Mage, 5, 60);
            Assert.AreEqual(before + 1, GameCharacter.Counter);
        }

        [TestMethod]
        public void Parse_ValidString_ReturnsObject()
        {
            var obj = GameCharacter.Parse("Alex,Warrior,10,100");

            Assert.AreEqual("Alex", obj.Name);
            Assert.AreEqual(CharacterClass.Warrior, obj.CharacterClass);
            Assert.AreEqual(10, obj.Level);
            Assert.AreEqual(100, obj.Health);
        }

        [TestMethod]
        public void Parse_InvalidString_ThrowsException()
        {
            try
            {
                GameCharacter.Parse("Alex,10");
                Assert.Fail("Exception was not thrown");
            }
            catch (FormatException)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        [DataRow("Alex,Warrior,10,100", true)]
        [DataRow("Alex,10", false)]
        [DataRow("", false)]
        public void TryParse_Test(string input, bool expected)
        {
            bool result = GameCharacter.TryParse(input, out _);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void ToString_ReturnsSupportedFormat()
        {
            string expected = "Alex,Warrior,10,100";
            string actual = character.ToString();

            Assert.AreEqual(expected, actual);
        }
    }
}
