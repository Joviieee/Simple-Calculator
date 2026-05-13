using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refined_Calculator_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool runAgain = true;

            while (runAgain)
            {
                Console.WriteLine("SIMPLE CALCULATOR");
                Console.WriteLine("-----------------");

                int number1;
                int number2;

                //Validate first Number
                while (true)
                {
                    Console.Write("Enter the First Number: ");
                    string firstInput = Console.ReadLine();

                    if(int.TryParse(firstInput, out number1))
                    {
                        break; //this exits the loop if valid
                    }
                    else
                    {
                        Console.WriteLine("Kindly enter a Valid Numeric Value.");
                    }
                }

                //validate second Number
                while (true)
                {
                    Console.Write("Enter the Second Number: ");
                    string secondInput = Console.ReadLine();

                    if(int.TryParse(secondInput, out number2))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Kindly enter a Valid Numeric Value.");
                    }
                }

                Console.WriteLine("SELECT OPERATION");
                Console.WriteLine("(1 - ADDITION, 2 - SUBTRACTION, 3 - MULTIPLICATION, 4 - DIVISION");
                Console.Write("Your Choice: ");
                string selection = Console.ReadLine();

                switch (selection)
                {
                    case "1":
                        Console.WriteLine($"{number1} + {number2} = {number1 + number2}");
                        break;
                    case "2":
                        Console.WriteLine($"{number1} - {number2} = {number1 - number2}");
                        break;
                    case "3":
                        Console.WriteLine($"{number1} * {number2} = {number1 * number2}");
                        break;
                    case "4":
                        if(number2 == 0)
                        {
                            Console.WriteLine("Error: Division by zero is not allowed");
                        }
                        else
                        {
                            Console.WriteLine($"{number1} / {number2} = {number1 / number2}");
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid Operation Selected");
                        break;
                }

                Console.Write("Do you want to perform another operation (Yes or No): ");
                string response = Console.ReadLine().ToLower();

                if(response == "no")
                {
                    runAgain = false;
                    Console.WriteLine("Program ended!");
                }
            }
        }
    }
}
