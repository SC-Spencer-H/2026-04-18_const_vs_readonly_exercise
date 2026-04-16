using System;
using System.Collections.Generic;
using System.Text;

namespace _2026_04_18_const_vs_readonly_exercise
{
    internal class Weapon
    {
        public const int MAX_WEAPON_LEVEL = 10;

        public readonly Guid Id;
        public readonly DateTime DateCreated;

        public string Name { get; set; }
        public int Damage { get; set; }

        public Weapon(string name, int damage)
        {
            Id = Guid.NewGuid();
            DateCreated = DateTime.Now;

            Name = name;
            Damage = damage;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Damage: {Damage}");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Created: {DateCreated:yyyy-MM-dd}");
            Console.WriteLine($"Max Weapon Level: {MAX_WEAPON_LEVEL}");
        }
    }
}
