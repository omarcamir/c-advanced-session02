namespace c_advanced_session02
{
    public class Product
    {
        public Product(int id, string name, string category, double price, int stock)
        {
            Id = id;
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
        }

        public Product()
        {

        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> func)
        {
            List<Product> searchResult = new List<Product>();

            foreach (var item in products)
            {
                if (func(item))
                {
                    searchResult.Add(item);
                }
            }
            return searchResult;
        }

        public static void Print(string title, List<Product> productList)
        {
            if (!string.IsNullOrWhiteSpace(title))
            {

                Console.WriteLine($"\n---{title}---\n");
            }
            foreach (var item in productList)
            {
                Console.WriteLine($"{item.Name} - {item.Price}$ (Stock: {item.Stock})");
            }

        }

        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var item in products)
            {
                action(item);
            }

        }

        public static List<string> TransformProducts(List<Product> products, Func<Product, string> func)
        {

            List<string> summaryList = new();
            foreach (var item in products)
            {

                summaryList.Add(func(item));
            }
            return summaryList;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
            List<Product> filteredList = new();
            foreach (var item in products)
            {
                if (predicate(item))
                {

                    filteredList.Add(item);
                }
            }
            return filteredList;

        }
    }
}
