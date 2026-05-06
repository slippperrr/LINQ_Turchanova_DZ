using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Zadanie_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var youngPeople = File.ReadAllLines("people.txt")
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => line.Split(' '))
                .Where(parts => parts.Length == 5)
                .Select(parts => new
                {
                    LastName = parts[0],
                    FirstName = parts[1],
                    Patronymic = parts[2],
                    Age = int.Parse(parts[3]),
                    Weight = int.Parse(parts[4])
                })
                .Where(person => person.Age < 40)
                .OrderBy(person => person.Age);

            Console.WriteLine("Люди младше 40 лет:");
            foreach (var person in youngPeople)
            {
                Console.WriteLine($"{person.LastName} {person.FirstName} {person.Patronymic}, возраст: {person.Age}, вес: {person.Weight}");
            }

            int count = youngPeople.Count();
            Console.WriteLine($"Всего найдено: {count} человек(а)");

            if (count > 0)
            {
                double avgAge = youngPeople.Average(p => p.Age);
                int minAge = youngPeople.Min(p => p.Age);
                int maxAge = youngPeople.Max(p => p.Age);

                Console.WriteLine($"Средний возраст: {avgAge:F1} лет");
                Console.WriteLine($"Минимальный возраст: {minAge}");
                Console.WriteLine($"Максимальный возраст: {maxAge}");
            }

            Console.ReadKey();
        }
    }
}

