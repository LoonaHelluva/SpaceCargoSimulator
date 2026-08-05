using System;
using System.Security.AccessControl;

namespace Zephir
{
    public class MainInterface
    {
        public static void Main(string[] args)
        {

        }

        public record Resource(string Name, ResourceTypes Type, int Ammount, double cost);

        public enum ResourceTypes
        {
            FOOD,
            MATERIAL,
            FUEL
        }
    }
}