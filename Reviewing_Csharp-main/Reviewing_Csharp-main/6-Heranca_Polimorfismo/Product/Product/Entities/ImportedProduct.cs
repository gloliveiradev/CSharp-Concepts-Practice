using System.Globalization;

namespace Product.Entities
{
    public class ImportedProduct : ProductCommon
    {
        public decimal CustomsFee { get; private set; }

        public ImportedProduct(decimal customsFee, string name, decimal price) : base(name, price)
        {
            CustomsFee = customsFee;
        }

        public decimal TotalPrice()
        {
            return Price + CustomsFee;
        }

        public override string PriceTag()
        {
            return $"{Name} $ {TotalPrice().ToString("F2", CultureInfo.InvariantCulture)} (Customs fee: $ {CustomsFee.ToString("F2", CultureInfo.InvariantCulture)})";
        }
    }
}
