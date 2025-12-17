using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Lab7
{
    public static class GameCharacterFileService
    {
        public static void SaveToCsv(List<GameCharacter> characters, string path)
        {
            if (characters == null)
                throw new ArgumentNullException(nameof(characters));

            var lines = new List<string>
            {
                "Name;Class;Level;Health"
            };

            foreach (var character in characters)
            {
                lines.Add(character.ToString());
            }

            File.WriteAllLines(path, lines);
        }

        public static List<GameCharacter> LoadFromCsv(string path)
        {
            var result = new List<GameCharacter>();

            if (!File.Exists(path))
                throw new FileNotFoundException("CSV файл не знайдено", path);

            var lines = File.ReadAllLines(path).Skip(1); 

            foreach (var line in lines)
            {
                if (GameCharacter.TryParse(line, out GameCharacter character))
                {
                    result.Add(character);
                }
            }

            return result;
        }

        public static void SaveToJson(List<GameCharacter> characters, string path)
        {
            if (characters == null)
                throw new ArgumentNullException(nameof(characters));

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(characters, options);
            File.WriteAllText(path, json);
        }

        public static List<GameCharacter> LoadFromJson(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("JSON файл не знайдено", path);

            string json = File.ReadAllText(path);

            var characters = JsonSerializer.Deserialize<List<GameCharacter>>(json);

            return characters ?? new List<GameCharacter>();
        }
    }
}
