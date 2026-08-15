using System.Runtime.CompilerServices;
using SpaceCargoSimulator.services;
using Zephir.Models;
using Zephir.services;
using Zephir.Services;

namespace Zephir.Core
{
    public class Zephir
    {
        public static void Main(string[] args)
        {
            Cargo cargo = GlobalVars.CargoDataBase.GetCargo();

            while (true)
            {
                Console.Clear();
                UserAction userAction;

                System.Console.WriteLine($"ZEPHIRUS\n\nMax capacity: {cargo.MaxCapacity}\nItems in Cargo: {cargo.Items.Count}/{cargo.MaxCapacity}\n");
                PrintCargoList(cargo.Items);
                System.Console.Write("\nChoose sction [A]Add [D]Drop [Q]Quit: ");

                userAction = ValidationHelper.GetCorrcetAction(Console.ReadLine());

                if (userAction != UserAction.Q)
                {
                    switch (userAction)
                    {
                        case UserAction.A:
                            cargo.Items.Add(Add());
                            GlobalVars.CargoDataBase.SaveCargoItems(cargo);
                            break;

                        case UserAction.D:
                            Item item = Delete(cargo);
                            cargo.Items.Remove(item);

                            GlobalVars.CargoDataBase.SaveCargoItems(cargo);
                            break;
                    }
                }
                else
                {
                    return;
                }
            }
        }

        public static void PrintCargoList(List<Item> items)
        {
            System.Console.WriteLine("Cargo list:");
            foreach (var item in items)
            {
                System.Console.WriteLine($"[{item.Id}] {item.Name} {item.Type} {item.Amount}kg {item.Cost}$");
            }
        }



        public static Item Add() //On Add function
        {   //Initializing variables for item
            int id = DateTime.Now.Millisecond;
            string name;
            Models.Type type;
            int amount;
            int cost;

            //getting name
            System.Console.Write("Enter item's name: ");
            name = ValidationHelper.GetCorrectString(Console.ReadLine());

            //getting type
            System.Console.WriteLine("Types of item:" +
                                    "\n[FOOD]" +
                                    "\n[FUEL]" +
                                    "\n[MINERALS]" +
                                    "\n[MEDICINE]" +
                                    "\n[EQUIPMENT]");
            System.Console.WriteLine("Enter item's type: ");

            type = ValidationHelper.GetCorrectType(Console.ReadLine());

            //getting amount
            System.Console.Write("Enter ammount: ");

            amount = ValidationHelper.GetCorrectNum(Console.ReadLine());

            //getting cost
            System.Console.Write("Enter cost: ");
            cost = ValidationHelper.GetCorrectNum(Console.ReadLine());

            Item item = new Item(id, name, type, amount, cost);
            return item;
        }

        public static Item Delete(Cargo cargo)
        {
            System.Console.Write("Input id from cargo list: ");
            int correctNum = ValidationHelper.GetCorrectNum(Console.ReadLine());
            int id = ValidationHelper.GetCorrectId(correctNum, cargo.Items);

            Item itemToDelete = ValidationHelper.GetItemById(id, cargo.Items);
            return itemToDelete;
        }
    }
}