using System;
using System.Globalization;

namespace Exercicio2_Produto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter product data:");
            Console.Write("Name: ");
            string name = Console.ReadLine() ?? string.Empty;
            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
            Console.Write("Quantity in stock: ");
            int quantity = int.Parse(Console.ReadLine() ?? "0");

            InventoryProduct product = new InventoryProduct(name, price, quantity);

            Console.WriteLine("Product data: " + product);

            Console.Write("Enter the number of products to add to stock: ");
            int amountToAdd = int.Parse(Console.ReadLine() ?? "0");
            product.AddToStock(amountToAdd);
            Console.WriteLine("Updated data: " + product);

            Console.Write("Enter the number of products to remove from stock: ");
            int amountToRemove = int.Parse(Console.ReadLine() ?? "0");
            product.RemoveFromStock(amountToRemove);
            Console.WriteLine("Updated data: " + product);

        }
    }
}
