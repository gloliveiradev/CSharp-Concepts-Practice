namespace Comparison
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>();

            products.Add(new Product("TV", 900));
            products.Add(new Product("Notebook", 1200));
            products.Add(new Product("Camera", 450));

            products.Sort(CompareProductsByPrice);

            foreach (Product product in products)
            {
                Console.WriteLine(product);
            }
        }

        static int CompareProductsByName(Product product1, Product product2)
        {
            return string.Compare(product1.Name, product2.Name, StringComparison.OrdinalIgnoreCase);
        }

        static int CompareProductsByPrice(Product product1, Product product2)
        {
            return product1.Price.CompareTo(product2.Price);
        }
    }
}
