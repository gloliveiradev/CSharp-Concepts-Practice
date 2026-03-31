using System;
using System.Globalization;

namespace Product.Entities
{
    public class UsedProduct : ProductCommon
    {
        public DateTime ManufactureDate { get; private set; }

        public UsedProduct(DateTime manufactureDate, string name, decimal price) : base(name, price)
        {
            ManufactureDate = manufactureDate;
        }

        public override string PriceTag()
        {
            return $"{Name} (used) $ {Price.ToString("F2", CultureInfo.InvariantCulture)} (Manufacture date: {ManufactureDate:dd/MM/yyyy})";
        }
    }
}
