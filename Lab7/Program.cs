using System;
using System.Text;
using Lab7;

namespace Lab7
{
    class Program
    {
        static GameCharacterManager manager = new GameCharacterManager();
        static int maxCount;

        static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Введіть N (макс. кількість об'єктів): ");
            while (!int.TryParse(Console.ReadLine(), out maxCount) || maxCount <= 0)
                Console.Write("Помилка. Введіть коректне N: ");

            while (true)
            {
                ShowMenu();
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddCharacter(); break;
                    case "2": ShowAll(); break;
                    case "3": FindCharacter(); break;
                    case "4": DemoBehavior(); break;
                    case "5": DeleteCharacter(); break;
                    case "6": DemoStatic(); break;
                    case "7": SaveMenu(); break;
                    case "8": LoadMenu(); break;
                    case "9": ClearCollection(); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний пункт меню."); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n===== МЕНЮ =====");
            Console.WriteLine("1 – Додати об'єкт");
            Console.WriteLine("2 – Переглянути всі об'єкти");
            Console.WriteLine("3 – Знайти об'єкт");
            Console.WriteLine("4 – Продемонструвати поведінку");
            Console.WriteLine("5 – Видалити об'єкт");
            Console.WriteLine("6 – Продемонструвати static-методи");
            Console.WriteLine("7 – Зберегти колекцію у файл");
            Console.WriteLine("8 – Зчитати колекцію з файлу");
            Console.WriteLine("9 – Очистити колекцію");
            Console.WriteLine("0 – Вийти");
        }

        static void AddCharacter()
        {
            if (manager.Count >= maxCount)
            {
                Console.WriteLine("Досягнуто ліміту.");
                return;
            }

            Console.WriteLine("Введіть рядок (Name;Class;Level;Health):");
            string input = Console.ReadLine();

            if (GameCharacter.TryParse(input, out GameCharacter character))
            {
                manager.Add(character);
                Console.WriteLine("Обʼєкт додано.");
            }
            else
            {
                Console.WriteLine("Помилка створення обʼєкта.");
            }
        }

        static void ShowAll()
        {
            Console.WriteLine($"Кількість обʼєктів у колекції: {manager.Count}");
            foreach (var character in manager.GetAll())
                Console.WriteLine(character);
        }

        static void FindCharacter()
        {
            Console.Write("Введіть імʼя: ");
            string name = Console.ReadLine();

            var character = manager.FindByName(name);
            if (character == null)
                Console.WriteLine("Обʼєкт не знайдено.");
            else
                Console.WriteLine(character);
        }

        static void DeleteCharacter()
        {
            Console.Write("Імʼя для видалення: ");
            string name = Console.ReadLine();

            bool removed = manager.RemoveByName(name);
            Console.WriteLine(removed ? "Обʼєкт видалено." : "Обʼєкт не знайдено.");
        }

        static void DemoBehavior()
        {
            var all = manager.GetAll();
            if (all.Count == 0)
            {
                Console.WriteLine("Колекція порожня.");
                return;
            }

            all[0].Attack();
        }

        static void DemoStatic()
        {
            Console.WriteLine($"DefaultMaxHealth = {GameCharacter.DefaultMaxHealth}");
            Console.WriteLine("Персонаж рівня 12 сильний? " +
                GameCharacter.IsStrongCharacter(12));
        }

        static void ClearCollection()
        {
            manager.Clear();
            Console.WriteLine("Колекцію очищено.");
        }

        static void SaveMenu()
        {
            Console.WriteLine("1 – Зберегти у файл *.csv");
            Console.WriteLine("2 – Зберегти у файл *.json");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            Console.Write("Введіть імʼя файлу: ");
            string path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Некоректне імʼя файлу.");
                return;
            }

            if (choice == "1")
            {
                GameCharacterFileService.SaveToCsv(manager.GetAll(), path);
                Console.WriteLine("Колекцію збережено у CSV.");
            }
            else if (choice == "2")
            {
                GameCharacterFileService.SaveToJson(manager.GetAll(), path);
                Console.WriteLine("Колекцію збережено у JSON.");
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        static void LoadMenu()
        {
            Console.WriteLine("1 – Зчитати з файлу *.csv");
            Console.WriteLine("2 – Зчитати з файлу *.json");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            Console.Write("Введіть імʼя файлу: ");
            string path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Некоректне імʼя файлу.");
                return;
            }

            if (choice == "1")
            {
                var list = GameCharacterFileService.LoadFromCsv(path);
                foreach (var c in list)
                    manager.Add(c);

                Console.WriteLine($"Додано обʼєктів: {list.Count}");
            }
            else if (choice == "2")
            {
                var list = GameCharacterFileService.LoadFromJson(path);
                foreach (var c in list)
                    manager.Add(c);

                Console.WriteLine($"Додано обʼєктів: {list.Count}");
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }
    }
}
