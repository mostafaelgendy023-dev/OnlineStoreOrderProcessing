using System;
using System.Collections.Generic;

public static class TransformService
{
    
    public static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
    {
        List<string> result = new List<string>();
        foreach (var p in products)
        {
            result.Add(transform(p));
        }
        return result;
    }
}