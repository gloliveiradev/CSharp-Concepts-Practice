namespace ActionWithForeach
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>();

            products.Add(new Product("TV", 900.00m));
            products.Add(new Product("Notebook", 1200.00m));
            products.Add(new Product("Camera", 450.00m));

            products.ForEach(UpdatePrice);

            foreach (Product product in products)
                Console.WriteLine(product);
            
        }
        
        static void UpdatePrice(Product product)
        {
            product.Price += product.Price * 0.1m;
        }
    }
}
