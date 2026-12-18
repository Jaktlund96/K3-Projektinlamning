using System.Text.RegularExpressions;

namespace Resurskollen;

class Program
{
    static void Main(string[] args)
    {
        List<Product> products = new List<Product>
        {
            new Product(1, "Hjälm1", "Skyddsutrustning", "53", "Resurshubben"),
            new Product(2, "Hjälm1", "Skyddsutrustning", "53", "Resurshubben"),
            new Product(3, "Snowboardpjäxor", "Snowboard", "43", "Resurshubben"),
            new Product(4, "Skridskor", "Skridskor", "33", "Resurshubben"),
            new Product(5, "Snowboardhjälm", "Snowboard", "M", "Resurshubben"),
            new Product(6, "Overall", "Ytterplagg", "XS", "Resurshubben"),
            new Product(7, "Vinterskor", "Ytterplagg", "40", "Resurshubben"),
            new Product(8, "Vantar", "Ytterplagg", "M", "Resurshubben"),
            new Product(9, "Snowboardpjäxor", "Snowboard", "43", "Resurshubben"),
            new Product(10, "Snowboardpjäxor", "Snowboard", "42", "Resurshubben")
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

        //Test sökfunktion
        Console.WriteLine();
        SearchFunction(products, "Snowboardpjäxor", "", "");
        Console.WriteLine();
        SearchFunction(products, "", "Ytterplagg", "");
        Console.WriteLine();
        SearchFunction(products, "", "", "M");
        Console.WriteLine();
        SearchFunction(products, "Vantar", "Ytterplagg", "M");
        Console.WriteLine();
        SearchFunction(products, "", "", "");
        Console.WriteLine();
        SearchFunction(products, "ingen träff", "", "");

        //Sökfunktion
        static void SearchFunction(List<Product> products, string? searchTerm, string? categoryChoice, string? size)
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

            if (!string.IsNullOrWhiteSpace(size))
            {
                searchQuery = searchQuery.Where(p => p.Size.Equals(size, StringComparison.OrdinalIgnoreCase));
            }

            var results = searchQuery
                .OrderBy(product => product.Category)
                .ThenBy(product => product.ProductName)
                .ThenBy(product => product.Size)
                .Select(product => $"{product.ProductName} | {product.Category} | {product.Size} | {product.Location}")
                .ToList();

            if (results.Count() == 0)
            {
                Console.WriteLine("Inga träffar hittades.");
            }

            foreach (string line in results)
            {
                Console.WriteLine(line);
            }
            
        }
        
    }

}
