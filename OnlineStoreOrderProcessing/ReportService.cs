using System;
using System.Collections.Generic;

public static class ReportService
{
 
    public static void PrintReport(List<Product> products, Action<Product> printAction)
    {
        foreach (var p in products)
        {
            printAction(p);
        }
    }
}