using System;
using System.Globalization;

namespace Exercicio2_Produto
{
    public class InventoryProduct
    {
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }

        public InventoryProduct(string name, decimal price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public decimal TotalValueInStock()
        {
            return Price * Quantity;
        }

        public void AddToStock(int quantity)
        {
            if (quantity <= 0)
            {
                return;
            }

            Quantity += quantity;
        }

        public void RemoveFromStock(int quantity)
        {
            if (quantity <= 0)
            {
                return;
            }

            if (quantity > Quantity)
            {
                throw new InvalidOperationException("Cannot remove more items than available in stock.");
            }

            Quantity -= quantity;
        }

        public override string ToString()
        {
            return $"{Name}, $ {Price.ToString("F2", CultureInfo.InvariantCulture)}, {Quantity} units, Total: $ {TotalValueInStock().ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
