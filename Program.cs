namespace c_advanced_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new() {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            };


            List<Product> electronics = Product.SearchProducts(
                catalog,
                item => item.Category == "Electronics"
            );

            Product.Print("Electronics", electronics);

            Console.WriteLine("===================");

            List<Product> LessThan50 = Product.SearchProducts(
                catalog,
                item => item.Price < 50
                );

            Product.Print("Less than 50$", LessThan50);

            Console.WriteLine("===================");

            List<Product> ProductsInStock = Product.SearchProducts(
                catalog,
                item => item.Stock > 0
                );

            Product.Print("Products In Stock", ProductsInStock);

            Console.WriteLine("===================");

            List<Product> ClothingUnder100 = Product.SearchProducts(
                catalog,
                item => (item.Category == "Clothing" && item.Price < 100));

            Product.Print("ClothingUnder100", ClothingUnder100);

            Console.WriteLine("===================");
            Console.WriteLine("========Task3===========");

            Console.WriteLine("\n---Short Report---");
            Product.PrintReport(catalog, item => Console.WriteLine($"{item.Name} | Price: {item.Price}"));

            Console.WriteLine("\n---Detailed Report---");
            Product.PrintReport(catalog, item => Console.WriteLine($"[{item.Category}] {item.Name} | Price: {item.Price}$ | Stock: {item.Stock}"));

            Console.WriteLine("===================");
            Console.WriteLine("========Task3.2===========");

            List<string> summaryList = Product.TransformProducts(catalog, item => $"{item.Name} ({item.Price}$)");
            Console.WriteLine("\n---Summary List---");
            foreach (var item in summaryList)
            {
                Console.WriteLine(item);
            }

            List<string> priceLabels = Product.TransformProducts(catalog, item => $"{item.Name}: {(item.Price > 100 ? "Expensive" : "Affordable")}");

            Console.WriteLine("\n---Price Labels---");
            foreach (var item in priceLabels)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("===================");
            Console.WriteLine("========Task3.3===========");

            List<Product> lowStockProducts = Product.FilterProducts(catalog,
                item => item.Stock < 20
                );
            Console.WriteLine("\n---Low Stock Alert---");
            foreach (var item in lowStockProducts)
            {
                Console.WriteLine($"[LOW STOCK] {item.Name}: only {item.Stock} left!");
            }



        }
    }
}
