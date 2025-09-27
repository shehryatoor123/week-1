using System;

class PoliteGreeterApp
{
    static void Main()
    {
        string firstName, lastName;

        // Loop until valid first name is entered
        while (true)
        {
            Console.Write("Enter your first name: ");
            firstName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(firstName))
            {
                Console.WriteLine("❌ First name cannot be empty. Please try again.");
                continue;
            }

            firstName = firstName.Trim();
            break;
        }

        // Loop until valid last name is entered
        while (true)
        {
            Console.Write("Enter your last name: ");
            lastName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(lastName))
            {
                Console.WriteLine("❌ Last name cannot be empty. Please try again.");
                continue;
            }

            lastName = lastName.Trim();
            break;
        }

        // Get initials
        char firstInitial = char.ToUpperInvariant(firstName[0]);
        char lastInitial = char.ToUpperInvariant(lastName[0]);

        // Print polite greeting
        Console.WriteLine($"Hello, {firstName} {lastName} ({firstInitial}.{lastInitial}.)");
    }
}