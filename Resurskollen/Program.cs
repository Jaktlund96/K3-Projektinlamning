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
        
    }
}
