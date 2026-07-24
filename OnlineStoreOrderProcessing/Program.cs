using System;
using System.Collections.Generic;

public class Program
{
    public static void Main(string[] args)
    {
        List<Product> products = ProductCatalog.GetProducts();

        // Task 01: Smart Product Search
        Console.WriteLine("=== Electronics ===");
        var electronics = ProductSearchService.SearchProducts(products, p => p.Category == "Electronics");
        foreach (var p in electronics)
            Console.WriteLine($"{p.Name} - ${p.Price}");

        Console.WriteLine("\n=== Cheaper than $50 ===");
        var cheap = ProductSearchService.SearchProducts(products, p => p.Price < 50);
        foreach (var p in cheap)
            Console.WriteLine($"{p.Name} - ${p.Price}");

        Console.WriteLine("\n=== In Stock ===");
        var inStock = ProductSearchService.SearchProducts(products, p => p.Stock > 0);
        foreach (var p in inStock)
            Console.WriteLine($"{p.Name} - Stock: {p.Stock}");

        Console.WriteLine("\n=== Clothing under $100 ===");
        var clothing = ProductSearchService.SearchProducts(products, p => p.Category == "Clothing" && p.Price < 100);
        foreach (var p in clothing)
            Console.WriteLine($"{p.Name} - ${p.Price}");

        // Task 03.1: PrintReport
        Console.WriteLine("\n=== Short Report ===");
        ReportService.PrintReport(products, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

        Console.WriteLine("\n=== Detailed Report ===");
        ReportService.PrintReport(products, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

        // Task 03.2: TransformProducts
        Console.WriteLine("\n=== Summary List ===");
        var summaries = TransformService.TransformProducts(products, p => $"{p.Name} (${p.Price})");
        foreach (var s in summaries)
            Console.WriteLine(s);

        Console.WriteLine("\n=== Price Label ===");
        var labels = TransformService.TransformProducts(products, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
        foreach (var l in labels)
            Console.WriteLine(l);

        // Task 03.3: FilterProducts
        Console.WriteLine("\n=== Low-Stock Alert ===");
        var lowStock = FilterService.FilterProducts(products, p => p.Stock < 20);
        foreach (var p in lowStock)
            Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
    }
}