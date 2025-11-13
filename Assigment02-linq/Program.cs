using Assigment02_linq.Data;
using static Assigment02_linq.Data.ListGenerator;
namespace Assigment02_linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            #region n1
            //var firstOutOfStock = ProductList.First(p => p.UnitsInStock == 0);
            //Console.WriteLine("First product that is out of stock:");
            //Console.WriteLine($"{firstOutOfStock.ProductName} - Stock: {firstOutOfStock.UnitsInStock}");
            #endregion
            #region n2
            //var expensiveProduct = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //if (expensiveProduct != null)
            //    Console.WriteLine($"\nFirst product with price > 1000: {expensiveProduct.ProductName}, Price: {expensiveProduct.UnitPrice}");
            //else
            //    Console.WriteLine("\nNo product found with price > 1000.");
            #endregion
            #region n3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var secondGreaterThanFive = Arr.Where(n => n > 5).ElementAt(1); 
            //Console.WriteLine($"\nThe second number greater than 5 is: {secondGreaterThanFive}");
            #endregion
            #endregion
            #region Question2
            #region n1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int oddCount = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine($"Number of odd numbers: {oddCount}");
            #endregion
            #region n2
            //var customerOrdersCount =CustomerList.Select(c => new { c.CustomerName, OrderCount = c.Orders.Count() });
            //foreach (var c in customerOrdersCount)
            //    Console.WriteLine($"{c.CustomerName} - {c.OrderCount} orders");
            #endregion
            #region n3
            //var categoryCounts = ProductList.GroupBy(p => p.Category).Select(g => new { Category = g.Key, Count = g.Count() });
            //foreach (var cat in categoryCounts)
            //    Console.WriteLine($"{cat.Category} - {cat.Count} products");

            #endregion
            #region n4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //int sum = Arr.Sum();
            //Console.WriteLine($"Total of all numbers: {sum}");
            #endregion
            #region n5
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //int totalChars = words.Sum(w => w.Length);
            //Console.WriteLine($"Total number of characters: {totalChars}");
            #endregion
            #region n6
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //int shortest = words.Min(w => w.Length);
            //Console.WriteLine($"Shortest word length: {shortest}");
            #endregion
            #region n7
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //int longest = words.Max(w => w.Length);
            //Console.WriteLine($"Longest word length: {longest}");
            #endregion
            #region n8
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //double avgLength = words.Average(w => w.Length);
            //Console.WriteLine($"Average word length: {avgLength:F2}");
            #endregion
            #region n9
            //var stockPerCategory = ProductList.GroupBy(p => p.Category).Select(c => new { Category = c.Key, TotalStock = c.Sum(p => p.UnitsInStock) });
            //foreach (var cat in stockPerCategory)
            //    Console.WriteLine($"{cat.Category} - Total Stock: {cat.TotalStock}");
            #endregion
            #region n10
            //var cheapestPricePerCategory = ProductList.GroupBy(p => p.Category).Select(g => new{Category = g.Key,Cheapest = g.Min(p => p.UnitPrice)});
            //foreach (var cat in cheapestPricePerCategory)
            //    Console.WriteLine($"{cat.Category} - Cheapest Price: {cat.Cheapest:C}");
            #endregion
            #region n11
            //var cheapestProducts = from p in ProductList
            //                       group p by p.Category into g
            //                       let minPrice = g.Min(x => x.UnitPrice)
            //                       from item in g
            //                       where item.UnitPrice == minPrice
            //                       select new { g.Key, item.ProductName, item.UnitPrice };

            //foreach (var p in cheapestProducts)
            //    Console.WriteLine($"{p.Key} - {p.ProductName} - {p.UnitPrice:C}");

            #endregion
            #region n12
            //var maxPricePerCategory = ProductList.GroupBy(p => p.Category).Select(g => new{Category = g.Key,MostExpensive = g.Max(p => p.UnitPrice)});
            //foreach (var cat in maxPricePerCategory)
            //    Console.WriteLine($"{cat.Category} - Max Price: {cat.MostExpensive:C}");
            #endregion
            #region n13
            //var mostExpensiveProducts = from p in ProductList
            //                            group p by p.Category into g
            //                            let maxPrice = g.Max(x => x.UnitPrice)
            //                            from item in g
            //                            where item.UnitPrice == maxPrice
            //                            select new { g.Key, item.ProductName, item.UnitPrice };

            //foreach (var p in mostExpensiveProducts)
            //    Console.WriteLine($"{p.Key} - {p.ProductName} - {p.UnitPrice:C}");

            #endregion
            #region n14
            //var avgPricePerCategory = ProductList.GroupBy(p => p.Category).Select(g => new{Category = g.Key,AvgPrice = g.Average(p => p.UnitPrice)});
            //foreach (var cat in avgPricePerCategory)
            //    Console.WriteLine($"{cat.Category} - Average Price: {cat.AvgPrice:C}");

            #endregion
            #endregion
            #region Question3
            #region n1
            //var uniqueCategories = ProductList.Select(p => p.Category).Distinct();
            //Console.WriteLine("Unique Categories:");
            //foreach (var c in uniqueCategories)
            //    Console.WriteLine(c);
            #endregion
            #region n2
            //var productFirstLetters = ProductList.Select(p => p.ProductName[0]);
            //var customerFirstLetters = CustomerList.Select(c => c.CustomerName[0]);
            //var uniqueFirstLetters = productFirstLetters.Union(customerFirstLetters);
            //Console.WriteLine("\nUnique first letters from both lists:");
            //foreach (var letter in uniqueFirstLetters)
            //    Console.WriteLine(letter);
            #endregion
            #region n3
            //var productFirstLetters = ProductList.Select(p => p.ProductName[0]);
            //var customerFirstLetters = CustomerList.Select(c => c.CustomerName[0]);
            //var commonFirstLetters = productFirstLetters.Intersect(customerFirstLetters);
            //Console.WriteLine("\nCommon first letters:");
            //foreach (var letter in commonFirstLetters)
            //    Console.WriteLine(letter);
            #endregion
            #region n4
            //var productFirstLetters = ProductList.Select(p => p.ProductName[0]);
            //var customerFirstLetters = CustomerList.Select(c => c.CustomerName[0]);
            //var productOnlyFirstLetters = productFirstLetters.Except(customerFirstLetters);
            //Console.WriteLine("\nFirst letters only in products (not in customers):");
            //foreach (var letter in productOnlyFirstLetters)
            //    Console.WriteLine(letter);
            #endregion
            #region n5
            //var productEndings = ProductList.Select(p => p.ProductName.Length >= 3? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName);
            //var customerEndings = CustomerList.Select(c => c.CustomerName.Length >= 3? c.CustomerName.Substring(c.CustomerName.Length - 3) : c.CustomerName);
            //var allEndings = productEndings.Concat(customerEndings); 
            //Console.WriteLine("\nLast three characters from all names (with duplicates):");
            //foreach (var ending in allEndings)
            //    Console.WriteLine(ending);
            #endregion
            #endregion
            #region Question4
            #region n1
            //var first3OrdersInWA = CustomerList.Where(c => c.Region == "WA").SelectMany(c => c.Orders).Take(3);
            //Console.WriteLine("First 3 orders from customers in Washington:");
            //foreach (var order in first3OrdersInWA)
            //    Console.WriteLine($"Order ID: {order.OrderID}, Total: {order.Total}");

            #endregion
            #region n2
            //var allBut2OrdersInWA = CustomerList.Where(c => c.Region == "WA").SelectMany(c => c.Orders).Skip(2);
            //Console.WriteLine("\nAll but first 2 orders from customers in Washington:");
            //foreach (var order in allBut2OrdersInWA)
            //    Console.WriteLine($"Order ID: {order.OrderID}, Total: {order.Total}");

            #endregion
            #region n3
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((num, index) => num >= index);
            //Console.WriteLine("\nNumbers until a number is less than its index:");
            //foreach (var n in result)
            //    Console.WriteLine(n);

            #endregion
            #region n4
            //int[] numbers2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var fromDivisibleBy3 = numbers2.SkipWhile(n => n % 3 != 0);
            //Console.WriteLine("\nElements starting from first divisible by 3:");
            //foreach (var n in fromDivisibleBy3)
            //    Console.WriteLine(n);

            #endregion
            #region n5
            //int[] numbers3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var fromLessThanIndex = numbers3.SkipWhile((num, index) => num >= index);
            //Console.WriteLine("Elements starting from first number less than its index:");
            //foreach (var n in fromLessThanIndex)
            //    Console.WriteLine(n);

            #endregion
            #endregion
            #region Question5
            #region n1
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //bool containsEI = words.Any(w => w.Contains("ei"));
            //Console.WriteLine(containsEI ? "There is at least one word containing 'ei'." : "No words contain 'ei'.");
            #endregion
            #region n2
            //var categoriesWithOutOfStock = ProductList.GroupBy(p => p.Category).Where(g => g.Any(p => p.UnitsInStock == 0)).Select(g => new{Category = g.Key,Products = g.Select(p => p.ProductName)});
            //Console.WriteLine("\nCategories with at least one out-of-stock product:");
            //foreach (var category in categoriesWithOutOfStock)
            //{
            //    Console.WriteLine($"Category: {category.Category}");
            //    foreach (var p in category.Products)
            //        Console.WriteLine($"  - {p}");
            //}
            #endregion
            #region n3
            //var categoriesAllInStock = ProductList.GroupBy(p => p.Category).Where(g => g.All(p => p.UnitsInStock > 0)).Select(g => new{Category = g.Key,Products = g.Select(p => p.ProductName)});              
            //Console.WriteLine("Categories where all products are in stock:");
            //foreach (var category in categoriesAllInStock)
            //{
            //    Console.WriteLine($"Category: {category.Category}");
            //    foreach (var p in category.Products)
            //        Console.WriteLine($"  - {p}");
            //}
            #endregion
            #endregion
            #region Question6
            #region n1
            //List<int> numbers = new List<int>{0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15};
            //var numberGroups = from n in numbers
            //                   group n by n % 5 into g
            //                   select new { Remainder = g.Key, Numbers = g };

            //foreach (var group in numberGroups)
            //    Console.WriteLine($"Numbers with a remainder of {group.Remainder} when divided by 5 : \n{string.Join("\n", group.Numbers)} ");
            #endregion
            #region n2
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //var wordGroups = from w in words
            //                 group w by w[0] into g
            //                 orderby g.Key
            //                 select new { FirstLetter = g.Key, Words = g };
            //Console.WriteLine("Words grouped by first letter:\n");
            //foreach (var group in wordGroups)
            //    Console.WriteLine($"{group.FirstLetter}: {string.Join(", ", group.Words.Take(5))} ...");
            #endregion
            #region n3
            string[] Arr = { "from", "salt", "earn", "last", "near", "form" };
            var anagramGroups = Arr.GroupBy(w => new string(w.OrderBy(c => c).ToArray())).Select(g => new { Key = g.Key, Words = g.ToList() });
            foreach (var group in anagramGroups)
                Console.WriteLine($"{string.Join("\n", group.Words)} \n....");
            #endregion
            #endregion
        }

    }
}


