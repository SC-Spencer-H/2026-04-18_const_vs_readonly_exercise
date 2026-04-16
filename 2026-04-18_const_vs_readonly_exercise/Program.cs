
using _2026_04_18_const_vs_readonly_exercise;

internal class Program
{
    static void Main()
    {
        Weapon weapon = new Weapon("Iron Sword", 12);

        Console.WriteLine("Weapon Created");
        weapon.DisplayInfo();
    }
}

// REFLECTION QUESTIONS
//
// 1) Use const for values that are known before the program runs and never need to change
// 2) Use readonly for values that aren't known before runtime but don't need to be changed after initialization
// 3) readonly fields are a variable that can be assigned, but only once, only during initialization. Whereas a const is basically a specific named value. If you could 
//    assign to it, it would become a different value, which would defeat the purpose. 