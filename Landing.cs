
using System;

public class Project
{
    public static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine("Welcome to C# Game Central! What game would you like to play?");
        Console.WriteLine("1. Mad Libs");
        Console.WriteLine("E. Exit");

        string? gamePlay = Console.ReadLine();

        if (gamePlay == "1")
        {
            Console.ResetColor();
            SandboxProject.Program.Main();
        }
        else if (gamePlay?.ToUpper() == "E")
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Thanks for playing!");
            Console.ResetColor();
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid selection.");
            Console.ResetColor();
            
        }
    }
}
