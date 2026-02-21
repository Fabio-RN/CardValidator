using System;
using System.Xml;
using System.Security.Cryptography.Xml;
using System.Runtime.Intrinsics.Arm;

//TODO: Improve security (Encryption of sensitive data)


namespace CreditCard_Validator;

class Program
{
    static void Main(string[] args)
    {
        Menu menu = new Menu(); //Creates a new instance of the Menu class to access its methods.
        menu.Options(); //Calls the Options method from the Menu class to display the menu
    }
}