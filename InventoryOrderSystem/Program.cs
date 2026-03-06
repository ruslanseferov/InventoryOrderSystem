using System;
using System.Collections.Generic;
using System.Linq;

namespace InventoryOrderSystem
{
    class Program
    {
        static List<Product> products = new List<Product>();
        static List<Customer> customers = new List<Customer>();
        static List<Order> orders = new List<Order>();

        static int nextProductId = 1;
        static int nextCustomerId = 1;
        static int nextOrderId = 1;

        static void Main(string[] args)
        {
            RunMenu();
        }

        static void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("\nInventory & Order System");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Add Customer");
                Console.WriteLine("3. View Products");
                Console.WriteLine("4. View Customers");
                Console.WriteLine("5. Create Order");
                Console.WriteLine("6. Add Item To Order");
                Console.WriteLine("7. View Orders");
                Console.WriteLine("8. Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddProduct(); break;
                    case "2": AddCustomer(); break;
                    case "3": ShowProducts(); break;
                    case "4": ShowCustomers(); break;
                    case "5": CreateOrder(); break;
                    case "6": AddItemToOrder(); break;
                    case "7": ShowOrders(); break;
                    case "8": return;
                    default: Console.WriteLine("Invalid option."); break;
                }
            }
        }

        static void AddProduct()
        {
            string name = ReadNonEmptyString("Name: ");
            decimal price = ReadDecimal("Price: ", minValue: 0m);
            int stock = ReadInt("Stock Quantity: ", minValue: 0);

            var newProduct = new Product
            {
                Id = nextProductId++,
                Name = name,
                Price = price,
                StockQuantity = stock
            };

            products.Add(newProduct);
            Console.WriteLine($"Product added. ID: {newProduct.Id}");
        }

        static void AddCustomer()
        {
            string name = ReadNonEmptyString("Name: ");
            var newCustomer = new Customer
            {
                Id = nextCustomerId++,
                Name = name
            };

            customers.Add(newCustomer);
            Console.WriteLine($"Customer added. ID: {newCustomer.Id}");
        }

        static void ShowProducts()
        {
            Console.WriteLine("\nProducts:");
            if (!products.Any())
            {
                Console.WriteLine("  (no products)");
                return;
            }

            foreach (var product in products)
            {
                Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price:C}, Stock: {product.StockQuantity}");
            }
        }

        static void ShowCustomers()
        {
            Console.WriteLine("\nCustomers:");
            if (!customers.Any())
            {
                Console.WriteLine("  (no customers)");
                return;
            }

            foreach (var customer in customers)
            {
                Console.WriteLine($"ID: {customer.Id}, Name: {customer.Name}");
            }
        }

        static void CreateOrder()
        {
            if (!customers.Any())
            {
                Console.WriteLine("No customers available. Add a customer first.");
                return;
            }

            ShowCustomers();
            int customerId = ReadInt("Customer ID: ");
            var customer = FindCustomerById(customerId);
            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            var newOrder = new Order
            {
                Id = nextOrderId++,
                CustomerId = customerId,
                Date = DateTime.Now,
                TotalPrice = 0m
            };

            orders.Add(newOrder);
            Console.WriteLine($"Order created. Order ID: {newOrder.Id}");
        }

        static void AddItemToOrder()
        {
            if (!orders.Any())
            {
                Console.WriteLine("No orders exist. Create an order first.");
                return;
            }

            ShowOrdersBrief();
            int orderId = ReadInt("Order ID: ");
            var order = FindOrderById(orderId);
            if (order == null)
            {
                Console.WriteLine("Order not found.");
                return;
            }

            if (!products.Any())
            {
                Console.WriteLine("No products available. Add products first.");
                return;
            }

            ShowProducts();
            int productId = ReadInt("Product ID: ");
            var product = FindProductById(productId);
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                return;
            }

            Console.WriteLine($"Selected product: {product.Name} (Price: {product.Price:C}, Stock: {product.StockQuantity})");
            int quantity = ReadInt("Quantity: ", minValue: 1);
            if (product.StockQuantity < quantity)
            {
                Console.WriteLine("Not enough stock for this product.");
                return;
            }

            // Reduce stock
            product.StockQuantity -= quantity;

            // Create order item with snapshot of current price
            var newItem = new OrderItem
            {
                ProductId = productId,
                Quantity = quantity,
                PriceAtPurchase = product.Price
            };

            order.Items.Add(newItem);
            UpdateOrderTotal(order);

            Console.WriteLine("Item added to order.");
            Console.WriteLine($"Order {order.Id} new total: {order.TotalPrice:C}");
        }

        static void ShowOrders()
        {
            if (!orders.Any())
            {
                Console.WriteLine("\n(no orders)");
                return;
            }

            foreach (var order in orders)
            {
                var customer = FindCustomerById(order.CustomerId);
                string customerName = customer != null ? customer.Name : $"(ID {order.CustomerId})";
                Console.WriteLine($"\nOrder ID: {order.Id}, Customer: {customerName}, Date: {order.Date}, Total Price: {order.TotalPrice:C}");
                if (!order.Items.Any())
                {
                    Console.WriteLine("  (no items)");
                    continue;
                }

                foreach (var item in order.Items)
                {
                    var product = FindProductById(item.ProductId);
                    string productName = product != null ? product.Name : $"(ID {item.ProductId})";
                    Console.WriteLine($"  Product: {productName}, Product ID: {item.ProductId}, Quantity: {item.Quantity}, Price at Purchase: {item.PriceAtPurchase:C}");
                }
            }
        }

        // helper that shows brief list of orders for selection
        static void ShowOrdersBrief()
        {
            Console.WriteLine("\nOrders:");
            foreach (var order in orders)
            {
                Console.WriteLine($"ID: {order.Id}, Customer ID: {order.CustomerId}, Date: {order.Date}, Items: {order.Items.Count}, Total: {order.TotalPrice:C}");
            }
        }

        static Product FindProductById(int id) => products.FirstOrDefault(p => p.Id == id);
        static Customer FindCustomerById(int id) => customers.FirstOrDefault(c => c.Id == id);
        static Order FindOrderById(int id) => orders.FirstOrDefault(o => o.Id == id);

        static void UpdateOrderTotal(Order order)
        {
            decimal total = 0m;
            foreach (var item in order.Items)
            {
                total += item.PriceAtPurchase * item.Quantity;
            }

            order.TotalPrice = total;
        }

        // Input helpers with validation
        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Value cannot be empty.");
            }
        }

        static int ReadInt(string prompt, int? minValue = null, int? maxValue = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                {
                    if (minValue.HasValue && value < minValue.Value)
                    {
                        Console.WriteLine($"Value must be >= {minValue.Value}.");
                        continue;
                    }

                    if (maxValue.HasValue && value > maxValue.Value)
                    {
                        Console.WriteLine($"Value must be <= {maxValue.Value}.");
                        continue;
                    }

                    return value;
                }

                Console.WriteLine("Invalid integer. Try again.");
            }
        }

        static decimal ReadDecimal(string prompt, decimal? minValue = null, decimal? maxValue = null)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (decimal.TryParse(input, out decimal value))
                {
                    if (minValue.HasValue && value < minValue.Value)
                    {
                        Console.WriteLine($"Value must be >= {minValue.Value}.");
                        continue;
                    }

                    if (maxValue.HasValue && value > maxValue.Value)
                    {
                        Console.WriteLine($"Value must be <= {maxValue.Value}.");
                        continue;
                    }

                    return value;
                }

                Console.WriteLine("Invalid decimal. Try again.");
            }
        }
    }


    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }


    class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }


    class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateTime Date { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        public decimal TotalPrice { get; set; }
    }


    class OrderItem
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal PriceAtPurchase { get; set; }
    }
}