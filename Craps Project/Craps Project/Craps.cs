namespace Craps_Project;

public class Craps
{

    
    private static Random random = new Random();

    private static int RollDice()
    {
        int die1 = random.Next(1, 7);
        int die2 = random.Next(1, 7);
       
        Console.WriteLine($"You rolled {die1} + {die2} = {die1 + die2}");
        if (die1 == 3 && die2 == 3)
        {
            Console.WriteLine($"The hard way!");
        }

        if (die1 == 4 && die2 == 4)
        {
            Console.WriteLine($"The hard way!");
        }

        if (die1 == 2 && die2 == 2)
        {
            Console.WriteLine($"The hard way!");
        }

        if (die1 == 5 && die2 == 5)
        {
            Console.WriteLine($"The hard way!");
        }
        return die1 + die2;
        
    }

    public static void Play()
    {
        Console.WriteLine("Press any key to roll dice...");
        Console.ReadLine();
        
        int sumOfDice = RollDice();
        
        switch (sumOfDice)
        {
            case 7:
                Console.WriteLine("7 front line winner, take the donts and field, all working bets have action, pay behind!");
                return;
            case 11:
                Console.WriteLine("Yo 11, take the donts pay the line and field!");
                return;
            case 2:
                Console.WriteLine("2 craps 2, line in, donts win, double the field!");
                return;
            case 12:
                Console.WriteLine("12 craps 12, line in, bar the donts, double the field!");
                return;
            case 3:
                Console.WriteLine("3 craps 3, line in, donts win, single the field!");
                return;
            default:
                int point = sumOfDice;
                Console.WriteLine($"Your point is {point}. Keep rolling until you hit your point");
                
                while (true)
                {
                    Console.WriteLine("Press any key to roll dice...");
                    Console.ReadLine();
                    sumOfDice = RollDice();
                    if (sumOfDice == point)
                    {
                        Console.WriteLine($"{point} winner {point} take the donts pay the line.");
                        return;
                    }

                    if (sumOfDice == 2)
                    {
                        Console.WriteLine("2 craps 2, come away, pay the dont come, double the field.");
                    }

                    if (sumOfDice == 12)
                    {
                        Console.WriteLine("12 craps 12, come away, bar the dont come, double the field");
                    }
                    if (sumOfDice == 3)
                    {
                        Console.WriteLine("3 craps 3, come away, pay the dont come, single the field");
                    }

                    if (sumOfDice == 4 || sumOfDice == 9 || sumOfDice == 10)
                    {
                        Console.WriteLine($"{sumOfDice} field roll {sumOfDice} donts and comes travel to the {sumOfDice}");
                    }

                    if (sumOfDice == 11)
                    {
                        Console.WriteLine("Yo 11, take the dont come, good in the field and come");
                    }
                    else if (sumOfDice == 7)
                    {
                            Console.WriteLine("7 out 7 ,line in, donts win, last come gets some.");
                            return;
                    }
                }
                
        }
    }
}
