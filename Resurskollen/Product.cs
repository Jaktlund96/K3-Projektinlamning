using System;
using System.Collections.Generic;
using System.Text;

namespace Resurskollen
{
    public class Product
    {

        //Properties
        public int ProductId { get; }
        public string Category { get; }        
        public string ProductName { get; }
        public string Size { get; }
        public string Location { get; }

        //Constructor
        public Product(int productId, string productName, string category, string size, string location)
        {
            ProductId = productId;
            ProductName = productName;
            Category = category;            
            Size = size;
            Location = location;
        }
        //Property with null handling
        public string DisplaySize => string.IsNullOrWhiteSpace(Size) ? ("(storlek saknas)") : $"{Size.Trim()}";

        //Method Show details
        public string ShowDetails()
        {
            return $"Produkt ID: {ProductId}\nKategori: {Category}\nFöremål: {ProductName}\nStorlek: {DisplaySize}\nPlats: {Location}";

        }
    }
}
