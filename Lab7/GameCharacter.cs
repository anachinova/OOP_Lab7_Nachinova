using Lab7;
using System;

namespace Lab7
{
    public class GameCharacter
    {
        private string name;
        private int level;
        private int health;
        private CharacterClass characterClass;

        private static int counter;
        private static int defaultMaxHealth;

        static GameCharacter()
        {
            defaultMaxHealth = 100;
        }

        public static int Counter => counter;

        public static int DefaultMaxHealth
        {
            get => defaultMaxHealth;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value));
                defaultMaxHealth = value;
            }
        }

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentNullException(nameof(value));

                if (value.Length < 3 || value.Length > 12)
                    throw new ArgumentException("Ім'я має містити 3–12 символів.");

                name = value;
            }
        }

        public int Level
        {
            get => level;
            private set
            {
                if (value < 1 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(value));
                level = value;
            }
        }

        public int Health
        {
            get => health;
            set
            {
                if (value < 0 || value > DefaultMaxHealth)
                    throw new ArgumentOutOfRangeException(nameof(value));
                health = value;
            }
        }

        public CharacterClass CharacterClass
        {
            get => characterClass;
            set
            {
                if (!Enum.IsDefined(typeof(CharacterClass), value))
                    throw new ArgumentException("Некоректний клас персонажа.");
                characterClass = value;
            }
        }

        public bool IsAlive => Health > 0;

        public GameCharacter()
            : this("Unknown", CharacterClass.Warrior, 1, DefaultMaxHealth)
        {
        }

        public GameCharacter(string name, CharacterClass cls)
            : this(name, cls, 1, DefaultMaxHealth)
        {
        }

        public GameCharacter(string name, CharacterClass cls, int level, int health)
        {
            Name = name;
            CharacterClass = cls;
            Level = level;
            Health = health;
            counter++;
        }

        public static bool IsStrongCharacter(int level)
        {
            return level >= 10;
        }

        public static GameCharacter Parse(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                throw new ArgumentNullException(nameof(s));

            string[] parts = s.Split(';');
            if (parts.Length != 4)
                throw new FormatException("Очікується формат: Name;Class;Level;Health");

            string name = parts[0];
            CharacterClass cls = Enum.Parse<CharacterClass>(parts[1]);
            int level = int.Parse(parts[2]);
            int health = int.Parse(parts[3]);

            return new GameCharacter(name, cls, level, health);
        }

        public static bool TryParse(string s, out GameCharacter character)
        {
            character = null;
            try
            {
                character = Parse(s);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public override string ToString()
        {
            return $"{Name};{CharacterClass};{Level};{Health}";
        }

        public void Attack()
        {
        }
    }
}

