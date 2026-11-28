namespace Task_Session_01_LINQ 
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 01
            //var products = SeaFood.ProductList.Where(p => p.Category == "Seafood");
            //foreach (var item in products)
            //{
            //    Console.WriteLine($"Product: {item.ProductName}, Price: {item.UnitPrice}");
            //}
            #endregion
            #region Question 02
            //var products = SeaFood.ProductList.Select(p => p.ProductName);
            //foreach (var item in products)
            //{
            //    Console.WriteLine($"Product: {item}");
            //}

            #endregion
            #region Question 03
            //var products = SeaFood.ProductList.OrderBy(p => p.UnitPrice);
            //foreach (var item in products)
            //{
            //    Console.WriteLine($"Product: {item.ProductName}, Price: {item.UnitPrice}");
            //}
            #endregion
            #region Question 04
            //var products = SeaFood.ProductList.Where(p => p.UnitPrice >= 10m && p.UnitPrice < 20m);
            //foreach (var item in products)
            //{
            //    Console.WriteLine($"Product: {item.ProductName}, Price: {item.UnitPrice} , Category: {item.Category} ");
            //}
            #endregion
            #region Question 05
            //var products = SeaFood.ProductList.Where(p => p.UnitPrice > 0 && p.Category == "Condiments");
            //foreach (var item in products)
            //{
            //    Console.WriteLine($"Product: {item.ProductName}, Price: {item.UnitPrice} , Category: {item.Category} ");
            //}
            #endregion
            #region Question 06
            //var products = SeaFood.ProductList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out Of Stock",
            //    Stock = p.UnitsInStock
            //});

            //foreach (var item in products)
            //{
            //    Console.WriteLine($"Product: {item.Name}, Price: {item.Price} ,StockStatus: {item.StockStatus} With Number {item.Stock}");
            //}
            #endregion
            #region Question 07
            //var products = SeaFood.ProductList.Select((p, i) => $"{i + 1}. {p.ProductName}");
            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Question 08
            //var products = SeaFood.ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in products)
            //{
            //    Console.WriteLine($"Product: {item.ProductName}, Price: {item.UnitPrice} , Category: {item.Category} ");
            //}
            #endregion
            #region Question 09
            //var products = SeaFood.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in products)
            //{
            //    Console.WriteLine($"Product: {item.ProductName} , Stock : {item.UnitsInStock}");
            //}
            #endregion
            #region Question 10
            //var orders = from o in SeaFood.Orders
            //             from od in o.OrderDetails
            //             where o.OrderDate.Year >= 1997
            //             select new { o.CustomerID, o.OrderDate};

            //foreach (var item in orders)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Question 11
            //var products = SeaFood.ProductList.Select((p, i) => $"{i + 1} => {p.ProductName}");
            //foreach (var item in products)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Question 12
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var filterArr = Arr.OrderBy(a => a.Length).ThenBy(a => a , new Helper());
            //foreach (var item in filterArr)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Question 13
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BiUeBeRrY", "CiOvEr", "cHeRry" };
            //var filterArr = Arr.Where(a => char.ToLower(a[1]) == 'i').Reverse();
            //foreach (var item in filterArr)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
        }
    }
}
 