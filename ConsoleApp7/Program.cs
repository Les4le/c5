using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> questions = new List<string>()
        {
            "Що таке керований (managed) код?",
            "Що таке некерований (unmanaged) код?",
            "Яка різниця між керованим і некерованим кодом?",
            "Що таке .NET Framework?",
            "Що таке .NET Core?",
            "Яка різниця між .NET Framework, .NET Core?",
            "Що таке CLR?",
            "Що таке Common Type System (CTS)?",
            "Що таке Common Language Specification (CLS)?",
            "Що таке Intermediate Language (IL)?",
            "Що таке типи значення (value types)?",
            "Що таке посилальні типи (reference types)?",
            "Яка різниця між value types і reference types?",
            "Що таке Nullable типи?",
            "Масив — це value type чи reference type?",
            "String — це value type чи reference type?",
            "Що таке пакування (boxing) і розпакування (unboxing)?",
            "Коли необхідно використовувати пакування та розпакування?",
            "Які мінуси та плюси використання пакування та розпакування?",
            "Що таке інкапсуляція?",
            "Що таке поліморфізм?",
            "Що таке успадкування?",
            "Що таке клас?",
            "Що таке об'єкт?",
            "Що таке абстрактний клас?",
            "Що таке інтерфейс?",
            "Що таке sealed клас?",
            "Що таке virtual метод?",
            "Що таке override метод?",
            "Що таке new метод?",
            "Що таке метод класу?",
            "Що таке конструктор?",
            "Що таке фіналізатор?",
            "Що таке out параметри методів?",
            "Що таке ref параметри методів?",
            "Що таке params параметр?",
            "Що таке рекурсія?",
            "Що таке поле класу?",
            "Що таке статичне поле класу?",
            "Що таке readonly поле?",
            "Що таке const поле?",
            "Що таке властивість?",
            "Що таке ключове слово init?"
        };

            Random rnd = new Random();
            var selected = questions.OrderBy(x => rnd.Next()).Take(10).ToList();

            Console.WriteLine("Введіть повний путь к файлу де зберегти питання: ");
            string fullPath = Console.ReadLine();

            Console.WriteLine("=== 10 випадкових питань ===");
            foreach (var q in selected)
                Console.WriteLine("- " + q);

            File.WriteAllLines(fullPath, selected);

            Console.WriteLine("\nПитання записано у файл SelectedQuestions.txt");
        }
    }
}
