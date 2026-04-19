using LINQ02.Models;
using LINQ02.Source;

namespace LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //var topProducts = source.ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            //foreach (var p in topProducts)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}
            #endregion

            #region Q2
            //int pageNumber = 2;
            //int pageSize = 5;

            //var page2Products = source.ProductList
            //    .Skip((pageNumber - 1) * pageSize) 
            //    .Take(pageSize);

            //foreach (var p in page2Products)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //}
            #endregion

            #region Q3
            //        var result = source.ProductList
            //.OrderBy(p => p.UnitPrice)
            //.TakeWhile(p => p.UnitPrice < 25);

            //        foreach (var p in result)
            //        {
            //            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            //        }
            #endregion

            #region Q4
            //var seafoodProducts = source.ProductList.Where(p => p.Category == "Seafood");

            //bool allInStock = seafoodProducts.Any() &&
            //                  seafoodProducts.All(p => p.UnitsInStock > 0);

            //if (allInStock)
            //    Console.WriteLine("All Seafood products are in stock");
            //else
            //    Console.WriteLine("Some Seafood products are out of stock");
            #endregion

            #region Q5
            //int[] ids = { 3, 9, 13, 18 };

            //bool result = ids.Contains(9);

            //Console.WriteLine(result);
            #endregion

            #region Q6
            //       var result = source.ProductList
            //.GroupBy(p => p.Category)
            //.Select(g => new
            //{
            //    Category = g.Key,
            //    Count = g.Count()
            //});

            //       foreach (var g in result)
            //       {
            //           Console.WriteLine($"{g.Category} - {g.Count}");
            //       }
            #endregion

            #region Q7
            //       var result = source.ProductList
            //.GroupBy(p => p.Category);

            //       foreach (var g in result)
            //       {
            //           Console.WriteLine($"Category: {g.Key}");

            //           foreach (var name in g.Select(p => p.ProductName))
            //           {
            //               Console.WriteLine(name);
            //           }
            //           Console.WriteLine("------------------------");
            //       }
            #endregion

            #region Q8
            //        var result = source.ProductList
            //.GroupBy(p => p.Category)
            //.Where(g => g.Count() > 3);

            //        foreach (var g in result)
            //        {
            //            Console.WriteLine($"Category: {g.Key} - Count: {g.Count()}");
            //        }
            #endregion

            #region Q9
            //       var result =
            //from c in source.CustomerList
            //group c by c.Country into g
            //select new
            //{
            //    Country = g.Key,
            //    Count = g.Count(),
            //    TotalOrderValue = g
            //        .SelectMany(c => c.Orders ?? new Order[0])
            //        .Sum(o => o.Total)
            //};

            //       foreach (var item in result)
            //       {
            //           Console.WriteLine($"Country: {item.Country}");
            //           Console.WriteLine($"Customers Count: {item.Count}");
            //           Console.WriteLine($"Total Orders Value: {item.TotalOrderValue}");
            //           Console.WriteLine("----------------------------");
            //       }
            #endregion

            #region Q10
            //int result = source.ProductList.Sum(p => p.UnitsInStock);

            //Console.WriteLine($"Total Units In Stock: {result}");
            #endregion

            #region Q11
            //decimal minPrice = source.ProductList.Min(p => p.UnitPrice);
            //decimal maxPrice = source.ProductList.Max(p => p.UnitPrice);

            //Console.WriteLine($"Cheapest Price: {minPrice}");
            //Console.WriteLine($"Most Expensive Price: {maxPrice}");
            #endregion

            #region Q12
            //        var categories = source.ProductList
            //.Select(p => p.Category)
            //.Distinct();

            //        foreach (var category in categories)
            //        {
            //            Console.WriteLine(category);
            //        }
            #endregion

            #region Q13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            //var result = setA.Except(setB);

            //foreach (var id in result)
            //{
            //    Console.WriteLine(id);
            //}
            #endregion

            #region Q14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            //foreach (var country in result)
            //{
            //    Console.WriteLine(country);
            //}
            #endregion

            #region Q15
            //var productDict = source.ProductList.ToDictionary(p => p.ProductID);

            //if (productDict.TryGetValue(18, out var product))
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("Product not found");
            //}
            #endregion

            #region Q16
            //var product = source.ProductList.FirstOrDefault(p => p.UnitPrice > 50);

            //if (product != null)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("No product found");
            //}
            #endregion

            #region Q17
            //var product = source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            //if (product != null)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("No product found");
            //}
            #endregion

            #region Q18
            //        var table = Enumerable.Range(1, 10)
            //.Select(i => new { i, result = 7 * i });

            //        foreach (var item in table)
            //        {
            //            Console.WriteLine($"7 x {item.i} = {item.result}");
            //        }
            #endregion

            #region Q19
            //        var evens = Enumerable.Range(1, 30)
            //.Where(x => x % 2 == 0);

            //        foreach (var num in evens)
            //        {
            //            Console.WriteLine(num);
            //        }
            #endregion

            #region Q20
            //var result = source.ProductList.Select(p => p.ProductName).Take(3).Concat(source.CustomerList.Select(c => c.CompanyName).Take(3));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q21
    //        var result = source.ProductList.Zip(source.CustomerList,
    //(p, c) => $"{p.ProductName} sold to {c.CompanyName}");

    //        foreach (var item in result)
    //        {
    //            Console.WriteLine(item);
    //        }
            #endregion
        }
    }
}
