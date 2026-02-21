using System;
using System.Threading;

namespace CreditCard_Validator;

public class Menu
{
    public void Options()
    {
        bool isRunning = true;

        while (isRunning) //This while loop keeps the menu running until the user selects the exit option.
        {
            //The following lines display the menu to the user and is decorative to make it more visually.
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Welcome to your trusted bank");
            Console.WriteLine("-------------------------------------");
            Thread.Sleep(500);
            
            Console.WriteLine("\nSelect the operation you want to perform: ");
            Console.WriteLine("1. Create Credit Card");
            Console.WriteLine("2. Validate Credit Card");
            Console.WriteLine("3. Exit");
            Console.Write("\nSelect an option: ");
            //-------------------------------------------------------------------------------------------------
            if (int.TryParse(Console.ReadLine(), out int input))
            {
                switch (input) //This switch allows to select the option selected by the user and execute the corresponding code.
                {
                    case 1: //Case 1° executes the CreateCreditCard method from the CardGenerator class to create a new credit card.
                        Console.WriteLine("Entering the card creator...");
                        Thread.Sleep(1000);
                        Console.Clear();
                        CardGenerator.CreateCreditCard();
                        break;
                    case 2: //Case 2° executes the ValidateCard method from the Validator class to validate an existing credit card.
                        Console.WriteLine("Entering the card validator...");
                        Thread.Sleep(1000);
                        Console.Clear();
                        Validator.ValidateCard();
                        break;
                    case 3: //Case 3° exits the program by setting isRunning to false, which breaks the while loop and ends the program.
                        Console.WriteLine("Thank you for using our banking services. Goodbye!");
                        isRunning = false;
                        break;
                    default: //This default case handles any invalid input that is not 1, 2, or 3, prompting the user to try again.
                        Console.WriteLine("Invalid option. Please try again.");
                        Thread.Sleep(1000);
                        Console.Clear();
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number."); //This else statement handles any non-numeric input, prompting the user to enter a valid number.
                Thread.Sleep(1000);
                Console.Clear();
            }
        }
    }
}