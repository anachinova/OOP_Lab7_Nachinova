using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using Lab7;

namespace Tests
{
    [TestClass]
    public class GameCharacterFileServiceTests
    {
        private string csvPath;
        private string jsonPath;
        private List<GameCharacter> testCharacters;

        [TestInitialize]
        public void Setup()
        {
            csvPath = "test_characters.csv";
            jsonPath = "test_characters.json";

            testCharacters = new List<GameCharacter>
            {
                new GameCharacter("Alex", CharacterClass.Warrior, 10, 100),
                new GameCharacter("Tom", CharacterClass.Mage, 5, 80),
                new GameCharacter("Bob", CharacterClass.Archer, 7, 90)
            };
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(csvPath))
                File.Delete(csvPath);

            if (File.Exists(jsonPath))
                File.Delete(jsonPath);
        }

        [TestMethod]
        public void SaveToCsv_FileCreated()
        {
            GameCharacterFileService.SaveToCsv(testCharacters, csvPath);

            Assert.IsTrue(File.Exists(csvPath));
        }

        [TestMethod]
        public void LoadFromCsv_ReturnsCorrectCount()
        {
            GameCharacterFileService.SaveToCsv(testCharacters, csvPath);

            var result = GameCharacterFileService.LoadFromCsv(csvPath);

            Assert.AreEqual(3, result.Count);
        }

        [TestMethod]
        public void LoadFromCsv_SkipInvalidLines()
        {
            File.WriteAllLines(csvPath, new[]
            {
                "Alex;Warrior;10;100",
                "INVALID_LINE",
                "Tom;Mage;5;80"
            });

            var result = GameCharacterFileService.LoadFromCsv(csvPath);

            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public void SaveToJson_FileCreated()
        {
            GameCharacterFileService.SaveToJson(testCharacters, jsonPath);

            Assert.IsTrue(File.Exists(jsonPath));
        }

        [TestMethod]
        public void LoadFromJson_ReturnsCorrectCount()
        {
            GameCharacterFileService.SaveToJson(testCharacters, jsonPath);

            var result = GameCharacterFileService.LoadFromJson(jsonPath);

            Assert.AreEqual(3, result.Count);
        }
    }
}
