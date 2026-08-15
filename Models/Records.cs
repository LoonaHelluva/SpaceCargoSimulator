namespace Zephir.Models
{
    public record Item
    {
        public int Id
        {
            get; set;
        }
        public string Name
        {
            get; set;
        }
        public Type Type
        {
            get; set;
        }
        public int Amount
        {
            get; set;
        }
        public int Cost
        {
            get; set;
        }

        public Item(int id, string name, Type type, int amount, int cost)
        {
            Id = id;
            Name = name;
            Type = type;
            Amount = amount;
            Cost = cost;
        }
    }
}