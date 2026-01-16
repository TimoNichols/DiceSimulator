using System;

public class DiceSimulator
{
    private Random random;

    public DiceSimulator()
    {
        random = new Random();
    }

    public int[] RollDice(int numberOfRolls)
    {
        int[] results = new int[11];

        for (int i = 0; i < numberOfRolls; i++)
        {
            int die1 = random.Next(1, 7);
            int die2 = random.Next(1, 7);
            int sum = die1 + die2;
            results[sum - 2]++;
        }

        return results;
    }
}