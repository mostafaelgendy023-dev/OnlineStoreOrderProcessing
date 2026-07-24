using System;
using System.Collections.Generic;

public static class ProductSearchService
{
   
    public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
    {
        List<Product> result = new List<Product>();
        foreach (var p in products)
        {
            if (filter(p))
            {
                result.Add(p);
            }
        }
        return result;
    }
}