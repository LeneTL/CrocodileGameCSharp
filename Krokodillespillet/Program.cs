
namespace Krokodillespillet
{
    internal class Program
    {
        static void Main()
        {
            
            Variables variables = new Variables(); 
            Console.WriteLine("Crocodile Game!");
            Console.WriteLine("Which number is bigger? (< or >) Or maybe they're the same? (=)");
            RandomizedNumbers(variables);
        }
        static void RandomizedNumbers(Variables variables)
        {
            Random rand = new Random();
            variables.Number1 = rand.Next(1, 11);
            variables.Number2 = rand.Next(1, 11);

            Console.WriteLine($"{variables.Number1} _ {variables.Number2}");
            Answer(variables);
        }

        static void Answer(Variables variables)
        {
            string Answer = Console.ReadLine();
            if (Answer == ">")
            {
                if (variables.Number1 > variables.Number2)
                {
                    variables.Score++;
                    Console.WriteLine($"Right!\nYour Score is: {variables.Score}!");
                }
                else if (variables.Number1 <= variables.Number2)
                {
                    variables.Score--;
                    Console.WriteLine($"Wrong\nYour Score is: {variables.Score}...");
                }

                RandomizedNumbers(variables);
            }
            else if (Answer == "<")
            {
                if (variables.Number1 < variables.Number2)
                {
                    variables.Score++;
                    Console.WriteLine($"Right!\nYour Score is: {variables.Score}!");
                }
                else if (variables.Number1 > variables.Number2)
                {
                    variables.Score--;
                    Console.WriteLine($"Wrong\nYour Score is: {variables.Score}...");
                }

                RandomizedNumbers(variables);
            }
            else if (Answer == "=")
            {
                if (variables.Number1 == variables.Number2)
                {
                    variables.Score++;
                    Console.WriteLine($"Right!\nYour Score is: {variables.Score}!");
                }
                else
                {
                    variables.Score--;
                    Console.WriteLine($"Wrong\nYour Score is: {variables.Score}...");
                }

                RandomizedNumbers(variables);
            }
            else
            {
                Console.WriteLine($"That's not an answer\nYour Score ended at: {variables.Score}...");
            }
        }
    }
}
        //static int RandomizedNumbers()
        //{
        //    Random rand = new Random();
        //    int number1 = rand.Next(1, 11);
        //    int number2 = rand.Next(1, 11);
        //    int Score = 0;

        //    Console.WriteLine($"{number1} _ {number2}");
        //    //I WANT TO CUT THE FUNCTION HERE AND MAKE A Answer() Function
        //    string Answer = Console.ReadLine();
        //    if (Answer == ">")
        //    {
        //        if (number1 > number2)
        //        {
        //            Score++;
        //            Console.WriteLine($"Right!\nYour Score is: {Score}!");
        //        }
        //        else if (number1 < number2)
        //        {
        //            Score--;
        //            Console.WriteLine($"Wrong\nYour Score is: {Score}...");
        //        }

        //        Main();
        //        return Score;
        //    }
        //    else if (Answer == "<")
        //    {
        //        if (number1 < number2)
        //        {
        //            Score++;
        //            Console.WriteLine($"Right!\nYour Score is: {Score}!");
        //        }
        //        else if (number1 > number2)
        //        {
        //            Score--;
        //            Console.WriteLine($"Wrong\nYour Score is: {Score}...");
        //        }

        //        Main();
        //        return Score;
        //    }
        //    else if (Answer == "=")
        //    {
        //        if (number1 == number2)
        //        {
        //            Score++;
        //            Console.WriteLine($"Right!\nYour Score is: {Score}!");
        //        }
        //        else
        //        {
        //            Score--;
        //            Console.WriteLine($"Wrong\nYour Score is: {Score}...");
        //        }

        //        Main();
        //        return Score;
        //    }
        //    else
        //    {
        //        Console.WriteLine($"That's not an answer\nYour Score ended at: {Score}...");
        //    }
        //}