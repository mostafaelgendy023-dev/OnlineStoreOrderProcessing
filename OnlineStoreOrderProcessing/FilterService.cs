using System;
using System.Collections.Generic;

public static class FilterService
{

    public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
    {
        List<Product> result = new List<Product>();
        foreach (var p in products)
        {
            if (condition(p))
            {
                result.Add(p);
            }
        }
        return result;
    }
}