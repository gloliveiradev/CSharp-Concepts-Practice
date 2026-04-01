using System.Globalization;

namespace Comparison
{
    public class Product
    {
        public string Name { get; }
        public decimal Price { get; }

        public Product(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public override string ToString()
        {
            return $"Name: {Name} | Price: {Price.ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
