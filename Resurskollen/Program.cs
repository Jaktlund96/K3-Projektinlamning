namespace Resurskollen;

class Program
{
    static void Main(string[] args)
    {
        List<Product> products = new List<Product>
        {
            new Product(1, "Skyddsutrustning", "Hjälm1", "53"),
            new Product(2, "Skyddsutrustning", "Hjälm2", "56")
        };

        foreach (Product product in products)
        {
            Console.WriteLine(product.ShowDetails());
        }

        Dictionary<int, Product> productsById = new Dictionary<int, Product>();
        foreach(Product product in products)
        {
            bool added = productsById.TryAdd(product.ProductId, product);
            if (!added)
            {
                Console.WriteLine($"Dubbelt produkt ID: {product.ProductId}");
            }
        }
        int existingProductId = 1;
        if (productsById.TryGetValue(existingProductId, out Product? foundProduct))
        {
            Console.WriteLine($"Hittat: {foundProduct.ShowDetails()}");
        }
        else
        {
            Console.WriteLine($"Produkt med ID {existingProductId} hittades inte.");
        }

        HashSet<int> productIds = new HashSet<int>();
        foreach (Product product in products)
        {
            productIds.Add(product.ProductId);
        }
        Console.WriteLine($"Antal produkter: {productIds.Count}");
    }
}
