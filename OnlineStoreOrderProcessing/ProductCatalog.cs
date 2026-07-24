using System.Collections.Generic;

public static class ProductCatalog
{
    public static List<Product> GetProducts()
    {
        return new List<Product>
        {
            new Product(1, "Laptop", "Electronics", 1200, 15),
            new Product(2, "Phone", "Electronics", 800, 25),
            new Product(3, "Headphones", "Electronics", 45, 100),
            new Product(4, "T-Shirt", "Clothing", 20, 5),
            new Product(5, "Jeans", "Clothing", 60, 30),
            new Product(6, "Jacket", "Clothing", 90, 10),
            new Product(7, "Book", "Books", 15, 0),
            new Product(8, "Desk Chair", "Furniture", 150, 8),
            new Product(9, "Mouse", "Electronics", 25, 50),
            new Product(10, "Sofa", "Furniture", 500, 3)
        };
    }
}