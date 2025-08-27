using System;
namespace Mth
{
    class Calc
    {
        public static void Main(string[] args)
        {
            const char divide = '/';
            const char multiply = '*';
            const char add = '+';
            const char subtract = '-';

            // REMOVED: Unused commented variables num3 and num4


            Console.WriteLine("Enter the first number");
            int num1 = Convert.ToInt32(Console.ReadLine()); //First variable to take input

            Console.WriteLine("Enter the operator: ");
            char op = Convert.ToChar(Console.ReadLine()); //Enter the op 
            
            Console.WriteLine("Enter the second number");
            int num2 = Convert.ToInt32(Console.ReadLine()); //Second variable to take input
            

            switch(op)
            {
                case divide:
                    // FIXED: Added division by zero check before performing division
                    if (num2 == 0)
                    {
                        Console.WriteLine("Error: Cannot divide by zero");
                    }
                    else
                    {
                        Console.WriteLine($"The division of {num1} and {num2} is {num1 / num2}");
                    }
                    break;
                case multiply:
                 Console.WriteLine($"The product of {num1} and {num2} is {num1 * num2}");
                    break;
                case add:
                 Console.WriteLine($"The sum of {num1} and {num2} is {num1 + num2}");
                    break;
                case subtract:
                 Console.WriteLine($"The difference of {num1} and {num2} is {num1 - num2}");
                    break;
                // REMOVED: Invalid case statement with variables - division by zero check moved to divide case
                default:
                    Console.WriteLine($"Invalid operator");
                    break;
            }

            Console.WriteLine("Do you want to play again? (y/n)");
            char playAgain = Convert.ToChar(Console.ReadLine());
            if (playAgain == 'y')
            {
                Main(args);
            }
            // CLEANED UP: Removed unreachable comment about clear functionality 
        }
    }
}
