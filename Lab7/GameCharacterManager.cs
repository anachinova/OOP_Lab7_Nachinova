using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab7
{
    public class GameCharacterManager
    {
        private readonly List<GameCharacter> characters;

        public GameCharacterManager()
        {
            characters = new List<GameCharacter>();
        }

        public int Count => characters.Count;

        public void Add(GameCharacter character)
        {
            if (character == null)
                throw new ArgumentNullException(nameof(character));

            characters.Add(character);
        }

        public GameCharacter FindByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Імʼя не може бути порожнім");

            return characters.FirstOrDefault(c => c.Name == name);
        }

        public bool RemoveByName(string name)
        {
            var character = FindByName(name);
            if (character == null)
                return false;

            return characters.Remove(character);
        }

        public List<GameCharacter> GetAll()
        {
            return new List<GameCharacter>(characters);
        }

        public void Clear()
        {
            characters.Clear();
        }

        public int AddRange(IEnumerable<GameCharacter> items)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            int added = 0;
            foreach (var item in items)
            {
                if (item != null)
                {
                    characters.Add(item);
                    added++;
                }
            }
            return added;
        }
    }
}
