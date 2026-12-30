
bool isValidMode = false;

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Hello! What mode would you like to play today?");

while (isValidMode == false)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Current modes available: \n 1. Easy");

    Console.ForegroundColor = ConsoleColor.Cyan;
    string? Mode = Console.ReadLine();

    if (Mode == "1")
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("You have selected Easy mode!");

        // YOUR OLD CODE:
        // bool isValidMode = true;

        // WHAT WENT WRONG:
        // You used 'bool' again, which tries to DECLARE a new variable.
        // The variable already exists outside the while loop.
        // Instead, just change its value:

        isValidMode = true;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Invalid selection. Please try again.");

        // YOUR OLD CODE:
        // bool isValidMode = false;

        // WHAT WENT WRONG:
        // Same issue! You were trying to declare another variable.
        // Just update the existing variable instead:

        isValidMode = false;
    }

    // The while loop will continue until isValidMode becomes true.
}

// Reset the console text color when we're done.
Console.ResetColor();
