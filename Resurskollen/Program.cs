using System.Text.RegularExpressions;

namespace Resurskollen;

class Program
{
    static void Main(string[] args)
    {
        List<Product> products = new List<Product>
        {
            new Product(1, "Skyddsutrustning", "Hjälm1", "53", "Resurshubben"),
            new Product(2, "Skyddsutrustning", "Hjälm2", "53", "Resurshubben"),
            new Product(3, "Snowboard", "Snowboardpjäxor", "43", "Resurshubben"),
            new Product(4, "Skridskor", "Skridskor", "33", "Resurshubben"),
            new Product(5, "Snowboard", "Snowboardhjälm", "M", "Resurshubben"),
            new Product(6, "Ytterplagg", "Overall", "XS", "Resurshubben"),
            new Product(7, "Ytterplagg", "Vinterskor", "40", "Resurshubben"),
            new Product(8, "Ytterplagg", "Vantar", "M", "Resurshubben"),
            new Product(9, "Snowboard", "Snowboardpjäxor", "43", "Resurshubben"),
            new Product(10, "Snowboard", "Snowboardpjäxor", "42", "Resurshubben")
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

      
        var productQuery = products
            .Where(product => product.ProductName == "Overall" && product.Category == "Ytterplagg")
            .OrderBy(product => product.ProductId)
            .Select(product => $"{product.ProductName} | {product.Category} | {product.Size}");

        Console.WriteLine("Produkter tillhörande kategorin Ytterplagg:");

        //Alternativ för att visa inga träffar
        if (productQuery.Count() == 0)
        {
            Console.WriteLine("Inga träffar.");
        }

        foreach (string line in productQuery)
        {
            Console.WriteLine(line);        //En resultatrad representerar en produkt inom kategorin
        }

        //Kunna filtrera olika produkter efter storlek för att se hur många som finns kvar att eventuellt hyra.
        var productBySize = products
            .Where(product => product.ProductName == "Snowboardpjäxor")
            .GroupBy(product => product.Size);

        Console.WriteLine($"Antal storlekar för vald produkt:");
        foreach(var group in productBySize)
        {
            Console.WriteLine($"{group.Key}: {group.Count()}");
        }

        var result = products
            .Where(product => product.Location == "Resurshubben" && product.Category == "Ytterplagg")
            .Select(product => $"{product.ProductName} | {product.Category} | {product.Size} | {product.Location}")
            .ToList();

        foreach (string line in result)
        {
            Console.WriteLine(line);
        }

        SearchFunction(products, "Overall", "Ytterplagg");

        // In progress metod för sökfunktion
        static void SearchFunction(List<Product> products, string? searchTerm, string? categoryChoice)
        {
            IEnumerable<Product> searchQuery = products;

            if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                searchQuery = searchQuery.Where(p => p.ProductName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                }
            if (!string.IsNullOrWhiteSpace(categoryChoice))
                {
                searchQuery = searchQuery.Where(p => p.Category.Equals(categoryChoice, StringComparison.OrdinalIgnoreCase));
                }

            Console.WriteLine(searchQuery.ToString);
        }
        
    }

   
}
