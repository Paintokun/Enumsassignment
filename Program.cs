using System;

namespace ParsingEnumsAssignment
{
    // Step 1: Create an enum for the days of the week
    enum DaysOfWeek
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Step 2: Prompt the user to enter the current day of the week
            Console.WriteLine("Please enter the current day of the week:");

            // Store the user's input as a string
            string userInput = Console.ReadLine();

            try
            {
                // Step 3: Try to convert (parse) the user's input into the enum type
                DaysOfWeek currentDay = (DaysOfWeek)Enum.Parse(typeof(DaysOfWeek), userInput, true);

                // If parsing works, print the enum value back out to confirm
                Console.WriteLine("You entered: " + currentDay);
            }
            catch
            {
                Console.WriteLine("Please enter an actual day of the week.");
            }
            Console.ReadLine();
        }
    }
}
