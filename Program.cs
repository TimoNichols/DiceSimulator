using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine();

        int numberOfRolls;
        while (true)
        {
            Console.Write("How many dice rolls would you like to simulate? ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out numberOfRolls) && numberOfRolls > 0)
            {
                break;
            }
            else
            {
                Console.WriteLine("Please enter a valid positive number.");
            }
        }

        DiceSimulator simulator = new DiceSimulator();
        int[] results = simulator.RollDice(numberOfRolls);

        Console.WriteLine();
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {numberOfRolls}.");
        Console.WriteLine();

        for (int i = 0; i < results.Length; i++)
        {
            int diceValue = i + 2;
            double percentage = (double)results[i] / numberOfRolls * 100;
            int asteriskCount = (int)Math.Round(percentage);
            string asterisks = new string('*', asteriskCount);
            Console.WriteLine($"{diceValue,2}: {asterisks}");
        }

        Console.WriteLine();
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }
}