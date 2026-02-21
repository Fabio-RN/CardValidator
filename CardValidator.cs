using System;
using System.Globalization;
using System.IO.Compression;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Text;


namespace CreditCard_Validator
{
	public class Validator
	{
		public static void ValidateCard()
		{
			string filepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CreditCards.xml"); // Filepath to the XML file at the debug folder
			
			try // Try-catch to handle exceptions that may occur during file reading and validation process
			{
				XDocument document = XDocument.Load(filepath);

				// Get credit cards from XML
				var ReadCards = (from Card in document.Descendants("CreditCards") //Information needed to validate the card is extracted from the XML file and stored in a list of anonymous objects called ReadCards, which contains the card number, CVV, PIN, and expiration date for each card stored in the XML file. This allows the program to compare the user input with the stored information for validation.
								 select new
								 {
									 cardN = Card.Element("CardNumber")?.Value, 
									 cvv = Card.Element("CVV")?.Value,
									 pin = Card.Element("PIN")?.Value,
									 exp_date = Card.Element("ExpirationDate")?.Value,
								 }).ToList();

				if (ReadCards.Count == 0) // Validates if there are any cards stored in the XML file, if there are no cards, it will display a message and end the validation process
				{
					Console.WriteLine("No credit cards found in the database.");
					return;
				}

				Console.WriteLine("Answer the following questions to validate your card:");
				Console.WriteLine();

				// Display available cards
				int i = 1;
				foreach (var Card in ReadCards)
				{
					Console.WriteLine($"{i}. Card Number: {Card.cardN}"); // Displays the card number of each card stored in the XML file, allowing the user to select which card they want to validate by entering the corresponding number. The card number is displayed to help the user identify their card, but sensitive information like CVV and PIN are not displayed for security reasons.
					i++; // Increments the counter to display the next card number in the list.
				}

				// Get card selection
				Console.Write("\nWhich of the following is your card? "); // Prompts the user to select which card they want to validate by entering the corresponding number displayed in the list of available cards.
				if (!int.TryParse(Console.ReadLine(), out int cardSelection) || cardSelection < 1 || cardSelection > ReadCards.Count) // Validates if the user input is a valid integer and corresponds to one of the available card options, if the input is invalid, it will display an error message and end the validation process
				{
					Console.WriteLine("Invalid selection. Please try again."); // If the user input is invalid, it will display an error message and end the validation process	
					return;
				}

				// Get selected card information
				var selectedCard = ReadCards[cardSelection - 1];

				// Validate CVV
				Console.Write("Enter CVV: ");
				string? inputCVV = Console.ReadLine(); // Waits for the user to input the CVV and stores it in the inputCVV variable

				if (inputCVV != selectedCard.cvv) // Validates if the input cvv matches the one stored in the XML file for the selected card, if it doesn't match, it will display an error message and end the validation process
				{
					Console.WriteLine("Invalid CVV. Card validation failed.");  // If the CVV is incorrect, it will display an error message and end the validation process
					return;
				}

				// Validate PIN
				Console.Write("Enter PIN: ");
				string? inputPIN = Console.ReadLine(); // Waits for the user to input the PIN and stores it in the inputPIN variable

				if (inputPIN != selectedCard.pin) // Validates if the input PIN matches the one stored in the XML file for the selected card, if it doesn't match, it will display an error message and end the validation process
				{
					Console.WriteLine("Invalid PIN. Card validation failed.");
					return;
				}

				// Validate Expiration Date
				Console.Write("Enter Expiration Date (MM/YY): "); // Prompt user to enter expiration date in MM/YY format to validate his information
				string? inputExpDate = Console.ReadLine(); // Waits for the user to input the expiration date and stores it in the inputExpDate variable

				if (inputExpDate != selectedCard.exp_date) // Validates if the input expiration date matches the one stored in the XML file for the selected card, if it doesn't match, it will display an error message and end the validation process
				{
					Console.WriteLine("Invalid expiration date. Card validation failed.");
					return;
				}
			}
			catch (FileNotFoundException) // File not found exception handling, in case the CreditCards.xml file is missing from the debug folder
			{
				Console.WriteLine($"Error: CreditCards.xml file not found at {filepath}");
			}
			catch (Exception ex) // General exception handling for any other unforeseen errors that may occur during the validation process
			{
				Console.WriteLine($"Error: {ex.Message}");
			}
		}
	}
}