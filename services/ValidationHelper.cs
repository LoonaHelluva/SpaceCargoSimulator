using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.ServerSentEvents;
using System.Threading.Tasks;
using Zephir.Models;

namespace Zephir.services
{
    public class ValidationHelper
    {
        public static UserAction GetCorrcetAction(string userInput)
        {
            UserAction result;
            while (!Enum.TryParse<UserAction>(userInput, ignoreCase: true, out result))
            {
                System.Console.WriteLine("Incorrect action");
                System.Console.Write("Choose sction [A]Add [D]Drop [Q]Quit: ");
                userInput = Console.ReadLine();
            }

            return result;
        }

        public static string GetCorrectString(string userInput) //Returns non null, white space or emty strings, helps with string validation
        {
            while (string.IsNullOrEmpty(userInput) || string.IsNullOrWhiteSpace(userInput)) //userInput check and validating
            {
                System.Console.Write("STRING IS NULL, EMPTY OR CONTAINS WHITESAPCE\nTry again: ");
                userInput = Console.ReadLine();
            }

            return userInput;
        }

        public static Models.Type GetCorrectType(string userInput) //Function helps validate Type from user sting input
        {
            Models.Type result;

            while (!Enum.TryParse<Models.Type>(userInput, ignoreCase: true, out result)) //Check for corrcet parsing and asking for new input in case if was invalid
            {
                System.Console.Write("Incorrect Cargo Type\nTry again: ");

                userInput = Console.ReadLine();
            }

            return result;
        }

        public static int GetCorrectNum(string userInput)
        {
            int result;

            userInput = GetCorrectString(userInput); //Validating user input, to not let the user leave string null or white space or empty

            while (!int.TryParse(userInput, out result) && result <= 0)
            {
                System.Console.Write("INCORRECT NUMBER, SHOULD BE SIMPLE NUMBER (1,3,4,10,151 ...)" +
                                    "\n Try again: ");

                userInput = GetCorrectString(Console.ReadLine());
            }

            return result;
        }

        public static Item GetItemById(int id, List<Item> items)
        {
            Item itemToDelete = new Item(0, "none", Models.Type.EQUIPMENT, 0, 0);

            foreach (var item in items)
            {
                if (item.Id == id)
                {
                    itemToDelete = item;
                    break;
                }
            }

            return itemToDelete;
        }
        public static int GetCorrectId(int userInput, List<Item> items)
        {
            int resultId = LookForId(userInput, items);

            if (resultId == -1)
            {
                System.Console.Write("There is no such item with this ID\nTry again: ");

                resultId = LookForId(GetCorrectNum(Console.ReadLine()), items);
            }

            return resultId;
        }

        private static int LookForId(int userInput, List<Item> items)
        {
            int resultId = -1;
            foreach (var item in items)
            {
                if (item.Id == userInput)
                {
                    resultId = userInput;
                }
            }

            return resultId;
        }
    }
}