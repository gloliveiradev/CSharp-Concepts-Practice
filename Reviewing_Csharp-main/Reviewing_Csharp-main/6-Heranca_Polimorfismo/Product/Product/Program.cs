using System;
using Product.Entities;

namespace Product
{
    public class Program
    {
        static void Main(string[] args)
        {
            ImportedProduct importedProduct = new ImportedProduct(customsFee: 20.00m, name: "Tablet", price: 260.00m);
            ProductCommon commonProduct = new ProductCommon(name: "Notebook", price: 1100.00m);
            UsedProduct usedProduct = new UsedProduct(manufactureDate: DateTime.Now, name: "Iphone", price: 400.00m);

            Console.WriteLine(commonProduct.PriceTag());
            Console.WriteLine(usedProduct.PriceTag());
            Console.WriteLine(importedProduct.PriceTag());
        }
    }
}
