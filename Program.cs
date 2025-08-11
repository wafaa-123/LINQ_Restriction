using System;
using System.Linq;
using Day_01_G03; // علشان نستخدم ListGenerator

class Program
{
    static void Main()
    {
        #region 1. إيجاد كل المنتجات اللي المخزون فيها = صفر
        var outOfStockProducts = ListGenerator.ProductsList
            .Where(p => p.UnitsInStock == 0);

        Console.WriteLine("Products Out of Stock:");
        foreach (var product in outOfStockProducts)
        {
            Console.WriteLine(product);
        }
        Console.WriteLine("\n--------------------------------\n");
        #endregion

        #region 2. المنتجات اللي في المخزون وسعرها أكبر من 3
        var inStockExpensiveProducts = ListGenerator.ProductsList
            .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);

        Console.WriteLine("In Stock & Price > 3:");
        foreach (var product in inStockExpensiveProducts)
        {
            Console.WriteLine(product);
        }
        Console.WriteLine("\n--------------------------------\n");
        #endregion

        #region 3. الأرقام اللي طول اسمها أقل من قيمتها
        string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

        var shortNameDigits = Arr
            .Select((name, index) => new { Name = name, Value = index })
            .Where(x => x.Name.Length < x.Value);

        Console.WriteLine("Digits with name length < value:");
        foreach (var item in shortNameDigits)
        {
            Console.WriteLine($"{item.Value} - {item.Name}");
        }
        #endregion
    }
}
