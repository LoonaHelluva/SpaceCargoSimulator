namespace Zephir.Models
{
    public class SpaceShip
    {
        public string Name
        {
            get;
            private set;
        }

        public int Capacity
        {
            get;
            private set;
        }
        public int Load
        {
            get;
            private set;
        }

        public SpaceShip(string name, int capacity)
        {
            if (name is not null)
            {
                Name = name;
            }
            if (capacity > 0)
            {
                Capacity = capacity;
            }
        }
    }
}