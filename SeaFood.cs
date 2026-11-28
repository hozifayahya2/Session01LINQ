using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Session_01_LINQ
{
    public static class SeaFood
    {
        public static List<Product> ProductList = new()
        {
            new Product { ProductID = 1, ProductName = "Salmon", Category = "Seafood", UnitPrice = 15.99m, UnitsInStock = 50 },
            new Product { ProductID = 2, ProductName = "Shrimp", Category = "Seafood", UnitPrice = 12.99m, UnitsInStock = 100 },
            new Product { ProductID = 3, ProductName = "Lobster", Category = "Seafood", UnitPrice = 25.99m, UnitsInStock = 30 },
            new Product { ProductID = 4, ProductName = "Crab", Category = "Seafood", UnitPrice = 18.99m, UnitsInStock = 40 },
            new Product { ProductID = 5, ProductName = "Tuna", Category = "Seafood", UnitPrice = 14.99m, UnitsInStock = 60 },
            new Product { ProductID = 6, ProductName = "Chicken", Category = "Meat", UnitPrice = 9.99m, UnitsInStock = 80 },
            new Product { ProductID = 7, ProductName = "Beef", Category = "Meat", UnitPrice = 11.99m, UnitsInStock = 70 },
            new Product { ProductID = 8, ProductName = "Pork", Category = "Meat", UnitPrice = 10.99m, UnitsInStock = 90 },
            new Product { ProductID = 9, ProductName = "Broccoli", Category = "Vegetable", UnitPrice = 12.99m, UnitsInStock = 200 },
            new Product { ProductID = 10, ProductName = "Carrot", Category = "Vegetable", UnitPrice = 10.99m, UnitsInStock = 150 },
            new Product { ProductID = 11, ProductName = "Potato", Category = "Vegetable", UnitPrice = 10.99m, UnitsInStock = 300 },
            new Product { ProductID = 12, ProductName = "Apple", Category = "Fruit", UnitPrice = 10.49m, UnitsInStock = 250 },
            new Product { ProductID = 13, ProductName = "Banana", Category = "Fruit", UnitPrice = 18.79m, UnitsInStock = 400 },
            new Product { ProductID = 14, ProductName = "Orange", Category = "Fruit", UnitPrice = 10.29m, UnitsInStock = 350 },
            new Product { ProductID = 15, ProductName = "Milk", Category = "Dairy", UnitPrice = 20.49m, UnitsInStock = 180 },
            new Product { ProductID = 16, ProductName = "Cheese", Category = "Dairy", UnitPrice = 40.99m, UnitsInStock = 120 },
            new Product { ProductID = 17, ProductName = "Yogurt", Category = "Dairy", UnitPrice = 1.99m, UnitsInStock = 160 },
            new Product { ProductID = 18, ProductName = "Bread", Category = "Bakery", UnitPrice = 2.49m, UnitsInStock = 140 },
            new Product { ProductID = 19, ProductName = "Cake", Category = "Bakery", UnitPrice = 5.99m, UnitsInStock = 60 },
            new Product { ProductID = 20, ProductName = "Cookie", Category = "Bakery", UnitPrice = 3.49m, UnitsInStock = 100 },
            new Product { ProductID = 21, ProductName = "Ice Cream", Category = "Dessert", UnitPrice = 4.99m, UnitsInStock = 80 },
            new Product { ProductID = 22, ProductName = "Chocolate", Category = "Dessert", UnitPrice = 2.99m, UnitsInStock = 150 },
            new Product { ProductID = 23, ProductName = "Sirop d'érable", Category = "Condiments", UnitPrice = 28.50m, UnitsInStock = 113 },
            new Product { ProductID = 24, ProductName = "Vegie-spread", Category = "Condiments", UnitPrice = 43.90m, UnitsInStock = 24 },
            new Product { ProductID = 25, ProductName = "Sirop de fraise", Category = "Condiments", UnitPrice = 45.60m, UnitsInStock = 0 },
            new Product { ProductID = 26, ProductName = "Louisiana Fiery Hot Pepper Sauce", Category = "Condiments", UnitPrice = 21.05m, UnitsInStock = 76 },
            new Product { ProductID = 27, ProductName = "Louisiana Hot Spiced Okra", Category = "Condiments", UnitPrice = 17.00m, UnitsInStock = 4 },
            new Product { ProductID = 28, ProductName = "Original Frankfurter grüne Soße", Category = "Condiments", UnitPrice = 13.00m, UnitsInStock = 32 },
            new Product { ProductID = 29, ProductName = "Guaraná Fantástica", Category = "Beverages", UnitPrice = 4.50m, UnitsInStock = 20 },
            new Product { ProductID = 30, ProductName = "Sasquatch Ale", Category = "Beverages", UnitPrice = 14.00m, UnitsInStock = 111 },
            new Product { ProductID = 31, ProductName = "Steeleye Stout", Category = "Beverages", UnitPrice = 18.00m, UnitsInStock = 20 },
            new Product { ProductID = 32, ProductName = "Côte de Blaye", Category = "Beverages", UnitPrice = 263.50m, UnitsInStock = 17 },
            new Product { ProductID = 33, ProductName = "Chartreuse verte", Category = "Beverages", UnitPrice = 18.00m, UnitsInStock = 69 },
            new Product { ProductID = 34, ProductName = "Ipoh Coffee", Category = "Beverages", UnitPrice = 46.00m, UnitsInStock = 17 },
            new Product { ProductID = 35, ProductName = "Laughing Lumberjack Lager", Category = "Beverages", UnitPrice = 14.00m, UnitsInStock = 52 },
            new Product { ProductID = 36, ProductName = "Outback Lager", Category = "Beverages", UnitPrice = 15.00m, UnitsInStock = 15 },
            new Product { ProductID = 37, ProductName = "Rhönbräu Klosterbier", Category ="Beverages", UnitPrice = 18.00m, UnitsInStock = 57 },
        };
        public static List<Order> Orders = new()
        {
            new Order
            {
                OrderID = 10248, CustomerID = "VINET", OrderDate = new DateTime(1996, 7, 4),
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail { ProductID = 11, Quantity = 12 },
                    new OrderDetail { ProductID = 42, Quantity = 10 }
                }
            },
            new Order
            {
                OrderID = 10249, CustomerID = "TOMSP", OrderDate = new DateTime(1996, 7, 5),
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail { ProductID = 14, Quantity = 9 },
                    new OrderDetail { ProductID = 51, Quantity = 40 }
                }
            },
            new Order
            {
                OrderID = 10400, CustomerID = "EASTC", OrderDate = new DateTime(1997, 1, 1),
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail { ProductID = 2, Quantity = 5 },
                    new OrderDetail { ProductID = 9, Quantity = 20 }
                }
            },
            new Order
            {
                OrderID = 10500, CustomerID = "SAVEA", OrderDate = new DateTime(1997, 6, 15),
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail { ProductID = 4, Quantity = 15 }
                }
            },
            new Order
            {
                OrderID = 10700, CustomerID = "QUICK", OrderDate = new DateTime(1998, 3, 10),
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail { ProductID = 6, Quantity = 8 },
                    new OrderDetail { ProductID = 15, Quantity = 12 }
                }
            },
            new Order
            {
                OrderID = 10800, CustomerID = "HANAR", OrderDate = new DateTime(1998, 12, 30),
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail { ProductID = 20, Quantity = 3 }
                }
            }
        };

     }
}
