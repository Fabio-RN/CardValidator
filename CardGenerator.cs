using System;
using System.IO;
using System.Xml.Linq;
using System.Threading;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;


namespace CreditCard_Validator;

public class CardGenerator
{
    public class CreditCard
    {
        private static readonly Regex EmailRegex = new Regex(@"^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$", RegexOptions.IgnoreCase);
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int Age { get; set; }
        public string? Id { get; set; }
        public string? Address { get; set; }
        public int? ZipCode { get; set; }
        public string? Country { get; set; }
        public long? Phone { get; set; }
        private string? _email;
        public string? Email
        {
            get => _email;
            set
            {
                if (EmailRegex.IsMatch(value ?? ""))
                    _email = value;
                else
                    throw new ArgumentException("Email inválido");
            }
        }
    }
    public static void CreateCreditCard()
    {
        CreditCard card = new CreditCard();
        Random generator = new Random();

        long cardNumber = generator.NextInt64(1000000000000000, 9999999999999999);
        long cvv = generator.NextInt64(100, 999);
        long pin = generator.NextInt64(1000, 9999);
        long balance = generator.NextInt64(1000, 100000);
        DateTime expirationDate = DateTime.Now.AddYears(5);

        Console.WriteLine("Enter the following information to create your credit card: ");

        card.FirstName = ReadFields("First Name: ");
        card.LastName = ReadFields("Last Name(s): ");

        int age;
        while (!int.TryParse(ReadFields("Age: "), out age))
        {
            Console.WriteLine("Please enter a valid age.");
        }
        card.Age = age;
        if (age < 18)
        {
            Console.WriteLine("You must be at least 18 years old to create a credit card.");
            return;
        }
        else if (age > 120)
        {
            Console.WriteLine("The age entered is not available in the system.");
            return;
        }
        card.Id = ReadFields("ID: ");
        card.Address = ReadFields("Address: ");
        card.ZipCode = int.Parse(ReadFields("Postal Code: "));
        card.Country = ReadFields("Country: ");
        card.Phone = long.Parse(ReadFields("Phone: "));
        card.Email = ReadFields("Email: ");

        string filepath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CreditCards.xml");
        XDocument collectedInfo;

        if (File.Exists(filepath))
        {
            collectedInfo = XDocument.Load(filepath);
        }
        else
        {
            collectedInfo = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XComment("List of Credit Cards"),
                new XElement("Cards")
            );
        }

        collectedInfo.Root?.Add(
            new XElement("CreditCards",
                new XElement("FirstName", card.FirstName),
                new XElement("LastName", card.LastName),
                new XElement("Age", card.Age),
                new XElement("Id", card.Id),
                new XElement("Address", card.Address),
                new XElement("ZipCode", card.ZipCode),
                new XElement("Country", card.Country),
                new XElement("Phone", card.Phone),
                new XElement("Email", card.Email),
                new XElement("CardNumber", cardNumber),
                new XElement("CVV", cvv),
                new XElement("PIN", pin),
                new XElement("Balance", balance),
                new XElement("ExpirationDate", expirationDate.ToString("MM/yyyy"))
            )
        );
        collectedInfo.Save(filepath);

        static string ReadFields(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? "";
        }

        Console.Write("Processing...");
        Thread.Sleep(2000);
        Console.Clear();
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("Your credit card was created successfully.");
        Console.WriteLine($"Card Number: {cardNumber}");
        Console.WriteLine($"CVV: {cvv}");
        Console.WriteLine($"PIN: {pin}");
        Console.WriteLine($"Expiration Date: {expirationDate:MM/yyyy}");
        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey();
        Thread.Sleep(1000);
        Console.Clear();
    }
}