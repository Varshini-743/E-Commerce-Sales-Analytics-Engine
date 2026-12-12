
using System;
using System.Collections.Generic;
using System.Linq;

namespace SalesAnalyticsEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            var deliveredOrders = orders.Where(o => o.IsDelivered);

            var highValueOrders = orders.Where(o => o.TotalAmount > 500);

            var customerNames = orders.Select(o => o.CustomerName);

            var sortedOrders = orders.OrderByDescending(o => o.TotalAmount);

            decimal totalRevenue = orders.Sum(o => o.TotalAmount);

            decimal averageOrderAmount = orders.Average(o => o.TotalAmount);

            decimal highestOrder = orders.Max(o => o.TotalAmount);

            decimal lowestOrder = orders.Min(o => o.TotalAmount);

            int totalOrders = orders.Count();

            int deliveredCount = orders.Count(o => o.IsDelivered);

            var categorySales = orders
                .GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    TotalSales = g.Sum(o => o.TotalAmount)
                });

            var topThreeOrders = orders
                .OrderByDescending(o => o.TotalAmount)
                .Take(3);

            Console.WriteLine("E-COMMERCE SALES ANALYTICS");

            Console.WriteLine("\nTotal Orders: " + totalOrders);
            Console.WriteLine("Total Revenue: " + totalRevenue);
            Console.WriteLine("Average Order Amount: " + averageOrderAmount);
            Console.WriteLine("Highest Order: " + highestOrder);
            Console.WriteLine("Lowest Order: " + lowestOrder);
            Console.WriteLine("Delivered Orders: " + deliveredCount);

            Console.WriteLine("\nDelivered Customers:");
            Console.WriteLine(string.Join(", ", deliveredOrders.Select(o => o.CustomerName)));

            Console.WriteLine("\nHigh Value Orders:");
            Console.WriteLine(string.Join(", ", highValueOrders.Select(o => o.CustomerName)));

            Console.WriteLine("\nCustomer Names:");
            Console.WriteLine(string.Join(", ", customerNames));

            Console.WriteLine("\nOrders Sorted by Amount:");
            Console.WriteLine(string.Join(Environment.NewLine,
                sortedOrders.Select(o => o.CustomerName + " - " + o.TotalAmount)));

            Console.WriteLine("\nCategory-wise Sales:");
            Console.WriteLine(string.Join(Environment.NewLine,
                categorySales.Select(g => g.Category + " - " + g.TotalSales)));

            Console.WriteLine("\nTop 3 Orders:");
            Console.WriteLine(string.Join(Environment.NewLine,
                topThreeOrders.Select(o => o.CustomerName + " - " + o.TotalAmount)));
        }
    }
}
