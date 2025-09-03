using Day_01_Demo_Part_02;
using System;
using System.Collections.Generic;
using System.Linq;

namespace linq_task2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Sample data (replace with your Customers, Products, Orders, etc.)
            var numbers = new List<int> { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var words = new List<string> { "cherry", "apple", "blueberry", "apricot", "banana" };

            var products = ListGenerators.ProductList;

            var customers = ListGenerators.CustomerList;

            // --------------------------------------------------------------------------------------------------------------
            // LINQ - Set Operators

            Console.WriteLine("*************LINQ - Set Operators*****************\n");

            #region Task 1: Find unique Category names
            var resSet1 = (from p in products select p.Category).Distinct();

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resSet1) Console.WriteLine(item);
            Console.WriteLine("==================================================");

            var ResSet1 = products.Select(p => p.Category).Distinct();

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResSet1) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            #region Task 2: Unique first letters from products and customers
            var resSet2 = (from p in products select p.ProductName[0])
                          .Union(from c in customers select c.CompanyName[0]);

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resSet2) Console.WriteLine(item);
            Console.WriteLine("==================================================");

            var ResSet2 = products.Select(p => p.ProductName[0])
                                  .Union(customers.Select(c => c.CompanyName[0]));

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResSet2) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            #region Task 3: Common first letters
            var resSet3 = (from p in products select p.ProductName[0])
                          .Intersect(from c in customers select c.CompanyName[0]);

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resSet3) Console.WriteLine(item);
            Console.WriteLine("==================================================");

            var ResSet3 = products.Select(p => p.ProductName[0])
                                  .Intersect(customers.Select(c => c.CompanyName[0]));

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResSet3) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            #region Task 4: Product letters not in customer letters
            var resSet4 = (from p in products select p.ProductName[0])
                          .Except(from c in customers select c.CompanyName[0]);

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resSet4) Console.WriteLine(item);
            Console.WriteLine("==================================================");

            var ResSet4 = products.Select(p => p.ProductName[0])
                                  .Except(customers.Select(c => c.CompanyName[0]));

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResSet4) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            #region Task 5: Concat last three characters of words
            var resSet5 = (from w in words select w.Substring(w.Length - 3))
                          .Concat(from w in words select w.Substring(0, 3));

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resSet5) Console.WriteLine(item);
            Console.WriteLine("==================================================");

            var ResSet5 = words.Select(w => w.Substring(w.Length - 3))
                               .Concat(words.Select(w => w.Substring(0, 3)));

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResSet5) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            // --------------------------------------------------------------------------------------------------------------
            // LINQ - Aggregate Operators

            Console.WriteLine("*************LINQ - Aggregate Operators*****************\n");

            #region Task 1: Count odd numbers
            var resAgg1 = (from n in numbers where n % 2 != 0 select n).Count();
            Console.WriteLine($"LINQ Query Syntax: {resAgg1}");

            var ResAgg1 = numbers.Count(n => n % 2 != 0);
            Console.WriteLine($"Method Syntax: {ResAgg1}");
            Console.WriteLine("==================================================");
            #endregion

            #region Task 2: Customer with order counts
            var resAgg2 = from c in customers
                          select new { c.CompanyName, OrdersCount = c.Orders.Count() };

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resAgg2) Console.WriteLine($"{item.CompanyName} => {item.OrdersCount}");
            Console.WriteLine("==================================================");

            var ResAgg2 = customers.Select(c => new { c.CompanyName, OrdersCount = c.Orders.Count });
            Console.WriteLine("Method Syntax:");
            foreach (var item in ResAgg2) Console.WriteLine($"{item.CompanyName} => {item.OrdersCount}");
            Console.WriteLine("==================================================");
            #endregion

            #region Task 3: Products grouped by category with count
            var resAgg3 = from p in products
                          group p by p.Category into g
                          select new { g.Key, Count = g.Count() };

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resAgg3) Console.WriteLine($"{item.Key} => {item.Count}");
            Console.WriteLine("==================================================");

            var ResAgg3 = products.GroupBy(p => p.Category)
                                  .Select(g => new { g.Key, Count = g.Count() });

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResAgg3) Console.WriteLine($"{item.Key} => {item.Count}");
            Console.WriteLine("==================================================");
            #endregion

            #region Task 4: Sum numbers
            var resAgg4 = (from n in numbers select n).Sum();
            Console.WriteLine($"LINQ Query Syntax: {resAgg4}");

            var ResAgg4 = numbers.Sum();
            Console.WriteLine($"Method Syntax: {ResAgg4}");
            Console.WriteLine("==================================================");
            #endregion

            // --------------------------------------------------------------------------------------------------------------
            // LINQ - Partitioning Operators

            Console.WriteLine("*************LINQ - Partitioning Operators*****************\n");

            #region Task 1: Take first 3 WA customer orders
            var resPart1 = (from c in customers
                            where c.Region == "WA"
                            from o in c.Orders.Take(3)
                            select o);

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resPart1) Console.WriteLine($"OrderID: {item.OrderID}");
            Console.WriteLine("==================================================");

            var ResPart1 = customers.Where(c => c.Region == "WA")
                                    .SelectMany(c => c.Orders.Take(3));

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResPart1) Console.WriteLine($"OrderID: {item.OrderID}");
            Console.WriteLine("==================================================");
            #endregion

            #region Task 2: Skip 2 numbers
            var resPart2 = (from n in numbers select n).Skip(2);
            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resPart2) Console.WriteLine(item);

            var ResPart2 = numbers.Skip(2);
            Console.WriteLine("Method Syntax:");
            foreach (var item in ResPart2) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            #region Task 3: TakeWhile numbers >= index
            var resPart3 = numbers.TakeWhile((n, i) => n >= i);
            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resPart3) Console.WriteLine(item);

            var ResPart3 = numbers.TakeWhile((n, i) => n >= i);
            Console.WriteLine("Method Syntax:");
            foreach (var item in ResPart3) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            #region Task 4: SkipWhile numbers not divisible by 3
            var resPart4 = numbers.SkipWhile(n => n % 3 != 0);
            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resPart4) Console.WriteLine(item);

            var ResPart4 = numbers.SkipWhile(n => n % 3 != 0);
            Console.WriteLine("Method Syntax:");
            foreach (var item in ResPart4) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            // --------------------------------------------------------------------------------------------------------------
            // LINQ - Quantifiers

            Console.WriteLine("*************LINQ - Quantifiers*****************\n");

            #region Task 1: Any word contains "ei"
            var resQuan1 = (from w in words where w.Contains("ei") select w).Any();
            Console.WriteLine($"LINQ Query Syntax: {resQuan1}");

            var ResQuan1 = words.Any(w => w.Contains("ei"));
            Console.WriteLine($"Method Syntax: {ResQuan1}");
            Console.WriteLine("==================================================");
            #endregion

            #region Task 2: Categories with any out-of-stock products
            var resQuan2 = from p in products
                           group p by p.Category into g
                           where g.Any(p => p.UnitsInStock == 0)
                           select g.Key;

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resQuan2) Console.WriteLine(item);

            var ResQuan2 = products.GroupBy(p => p.Category)
                                   .Where(g => g.Any(p => p.UnitsInStock == 0))
                                   .Select(g => g.Key);

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResQuan2) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            #region Task 3: Categories where all products in stock
            var resQuan3 = from p in products
                           group p by p.Category into g
                           where g.All(p => p.UnitsInStock > 0)
                           select g.Key;

            Console.WriteLine("LINQ Query Syntax:");
            foreach (var item in resQuan3) Console.WriteLine(item);

            var ResQuan3 = products.GroupBy(p => p.Category)
                                   .Where(g => g.All(p => p.UnitsInStock > 0))
                                   .Select(g => g.Key);

            Console.WriteLine("Method Syntax:");
            foreach (var item in ResQuan3) Console.WriteLine(item);
            Console.WriteLine("==================================================");
            #endregion

            // --------------------------------------------------------------------------------------------------------------
            // LINQ - Grouping Operators

            Console.WriteLine("*************LINQ - Grouping Operators*****************\n");

            #region Task 1: Group numbers by remainder % 5
            var resGroup1 = from n in numbers group n by n % 5;
            Console.WriteLine("LINQ Query Syntax:");
            foreach (var g in resGroup1)
            {
                Console.WriteLine($"Key {g.Key}:");
                foreach (var n in g) Console.WriteLine(n);
            }

            var ResGroup1 = numbers.GroupBy(n => n % 5);
            Console.WriteLine("Method Syntax:");
            foreach (var g in ResGroup1)
            {
                Console.WriteLine($"Key {g.Key}:");
                foreach (var n in g) Console.WriteLine(n);
            }
            Console.WriteLine("==================================================");
            #endregion

            #region Task 2: Group words by first letter
            var resGroup2 = from w in words group w by w[0];
            Console.WriteLine("LINQ Query Syntax:");
            foreach (var g in resGroup2)
            {
                Console.WriteLine($"Key {g.Key}:");
                foreach (var w in g) Console.WriteLine(w);
            }

            var ResGroup2 = words.GroupBy(w => w[0]);
            Console.WriteLine("Method Syntax:");
            foreach (var g in ResGroup2)
            {
                Console.WriteLine($"Key {g.Key}:");
                foreach (var w in g) Console.WriteLine(w);
            }
            Console.WriteLine("==================================================");
            #endregion
        }
    }
}