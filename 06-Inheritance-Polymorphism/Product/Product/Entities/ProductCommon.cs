using System.Globalization;

namespace Product.Entities
{
    public class ProductCommon
    {
        public string Name { get; protected set; }
        public decimal Price { get; protected set; }

        public ProductCommon(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        public virtual string PriceTag()
        {
            return $"{Name} $ {Price.ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
