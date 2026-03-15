using LINQ_Task.DataAccess;

namespace LINQ_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new BikeStores1Context();

            Console.WriteLine("1-List all customers' first and last names along with their email addresses.");
            var Q1 = context.Customers
                .Select(c => new
                {
                    Full_Name= c.FirstName+ " " + c.LastName,
                    c.Email
                })
                .ToList();

            Console.WriteLine("2-Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).");
            var Q2 = context.Orders
                .Where(o => o.StaffId == 3)
                .ToList();

            Console.WriteLine("3- Get all products that belong to a category named \"Mountain Bikes\".");
            var Q3 = context.Products
                .Where(p => p.Category.CategoryName == "Mountain Bikes")
                .ToList();

            Console.WriteLine("4-Count the total number of orders per store.");
            var Q4 = context.Stores
                .GroupBy(s => s.StoreId)
                .Select(g => new
                {
                    StoreId = g.Key,
                    OrderCount = g.SelectMany(s => s.Orders).Count()
                })
                .ToList();

            Console.WriteLine("5- List all orders that have not been shipped yet (shipped_date is null).");
            var Q5 = context.Orders
                .Where(o => o.ShippedDate == null)
                .ToList();

            Console.WriteLine("6- Display each customer’s full name and the number of orders they have placed.");
            var Q6 = context.Customers
                .Select(c => new
                {
                    Full_Name = c.FirstName + " " + c.LastName,
                    OrderCount = c.Orders.Count()
                })
                .ToList();

            Console.WriteLine("7- List all products that have never been ordered (not found in order_items).");
            var Q7 = context.Products
                .Where(p => !p.OrderItems.Any())
                .ToList();

            Console.WriteLine("8- Display products that have a quantity of less than 5 in any store stock.");
            var Q8 = context.Stocks
                .Where(s => s.Quantity < 5)
                .Select(s => s.Product)
                .Distinct()
                .ToList();

            Console.WriteLine("9- Retrieve the first product from the products table.");
            var Q9 = context.Products
                .FirstOrDefault();

            Console.WriteLine("10- Retrieve all products from the products table with a certain model year.");
            var Q10 = context.Products
                .Where(p => p.ModelYear == 2020)
                .ToList();

            Console.WriteLine("11- Display each product with the number of times it was ordered.");
            var Q11 = context.Products
                .Select(p => new
                {
                    p.ProductName,
                    OrderCount = p.OrderItems.Count()
                })
                .ToList();

            Console.WriteLine("12- Count the number of products in a specific category.");
            var Q12 = context.Categories
                .Where(c => c.CategoryName == "Road Bikes")
                .Select(c => new
                {
                    c.CategoryName,
                    ProductCount = c.Products.Count()
                })
                .FirstOrDefault();

            Console.WriteLine("13- Calculate the average list price of products.");
            var Q13 = context.Products
                .Average(p => p.ListPrice);

            Console.WriteLine("14- Retrieve a specific product from the products table by ID.");
            var Q14 = context.Products
                .FirstOrDefault(p => p.ProductId == 10);

            Console.WriteLine("15- List all products that were ordered with a quantity greater than 3 in any order.");
            var Q15 = context.OrderItems
                .Where(oi => oi.Quantity > 3)
                .Select(oi => oi.Product)
                .Distinct()
                .ToList();

            Console.WriteLine("16- Display each staff member’s name and how many orders they processed.");
            var Q16 = context.Staffs
                .Select(s => new
                {
                    Full_Name = s.FirstName + " " + s.LastName,
                    OrderCount = s.Orders.Count()
                })
                .ToList();

            Console.WriteLine("17- List active staff members only (active = true) along with their phone numbers.");
            var Q17 = context.Staffs
                .Where(s => s.Active == 1)
                .Select(s => s.Phone)
                .ToList();

            Console.WriteLine("18- List all products with their brand name and category name.");
            var Q18 = context.Products
                .Select(p => new
                {
                    p.ProductName,
                    p.Brand.BrandName,
                    p.Category.CategoryName
                })
                .ToList();

            Console.WriteLine("19- Retrieve orders that are completed.");
            var Q19 = context.Orders
                .Where(o => o.OrderStatus == 4)
                .ToList();

            Console.WriteLine("20- List each product with the total quantity sold (sum of quantity from order_items).");
            var q20 = context.Products
                .Select(p => new
                {
                    p.ProductName,
                    TotalSold = p.OrderItems.Sum(oi => oi.Quantity)
                }) 
                .ToList();








        }
    }
}
