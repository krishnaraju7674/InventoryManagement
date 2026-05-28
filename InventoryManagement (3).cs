using System;
using System.Collections.Generic;

// =============================================
// Inventory Management System
// Course Final Project - C# Console Application
// =============================================

// Product class to store product data
class Product
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }
}

class Program
{
    // List to store all products in memory
    static List<Product> productList = new List<Product>();

    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("     Inventory Management System        ");
        Console.WriteLine("========================================");

        bool running = true;

        // LOOP: Keep the menu running until user exits
        while (running)
        {
            Console.WriteLine("\nMain Menu:");
            Console.WriteLine("  1. Add new product");
            Console.WriteLine("  2. View all products");
            Console.WriteLine("  3. Update stock");
            Console.WriteLine("  4. Remove product");
            Console.WriteLine("  5. Exit");
            Console.Write("\nEnter your choice: ");

            string choice = Console.ReadLine();

            // CONTROL STRUCTURE: Switch statement for menu navigation
            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;
                case "2":
                    ViewInventory();
                    break;
                case "3":
                    UpdateStock();
                    break;
                case "4":
                    RemoveProduct();
                    break;
                case "5":
                    running = false;
                    Console.WriteLine("\nGoodbye! Exiting the system.");
                    break;
                default:
                    Console.WriteLine("\nInvalid choice. Please enter 1 to 5.");
                    break;
            }
        }
    }

    // METHOD: Add a new product to inventory
    static void AddProduct()
    {
        Console.WriteLine("\n--- Add New Product ---");

        // Get product name
        Console.Write("Enter product name: ");
        string name = Console.ReadLine();

        // CONTROL STRUCTURE: Validate name is not empty
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Error: Product name cannot be empty.");
            return;
        }

        // Check for duplicate name
        bool exists = false;
        for (int i = 0; i < productList.Count; i++)
        {
            if (productList[i].Name.ToLower() == name.ToLower())
            {
                exists = true;
                break;
            }
        }

        if (exists)
        {
            Console.WriteLine("Error: A product with that name already exists.");
            return;
        }

        // Get price
        Console.Write("Enter price: $");
        double price;
        bool validPrice = double.TryParse(Console.ReadLine(), out price);

        // CONTROL STRUCTURE: Validate price
        if (!validPrice || price < 0)
        {
            Console.WriteLine("Error: Please enter a valid price (0 or more).");
            return;
        }

        // Get quantity
        Console.Write("Enter stock quantity: ");
        int quantity;
        bool validQty = int.TryParse(Console.ReadLine(), out quantity);

        // CONTROL STRUCTURE: Validate quantity
        if (!validQty || quantity < 0)
        {
            Console.WriteLine("Error: Please enter a valid quantity (0 or more).");
            return;
        }

        // Add the product
        productList.Add(new Product(name, price, quantity));
        Console.WriteLine($"\nSuccess! '{name}' has been added to inventory.");
    }

    // METHOD: Display all products in inventory
    static void ViewInventory()
    {
        Console.WriteLine("\n--- Current Inventory ---");

        // CONTROL STRUCTURE: Check if inventory is empty
        if (productList.Count == 0)
        {
            Console.WriteLine("Inventory is empty. Add some products first.");
            return;
        }

        // Print table header
        Console.WriteLine($"\n{"#",-4} {"Name",-20} {"Price",-12} {"Stock",-10} {"Status"}");
        Console.WriteLine(new string('-', 60));

        // LOOP: for loop to display every product
        for (int i = 0; i < productList.Count; i++)
        {
            Product p = productList[i];

            // CONTROL STRUCTURE: if-else to show stock status
            string status;
            if (p.Quantity == 0)
            {
                status = "OUT OF STOCK";
            }
            else if (p.Quantity <= 5)
            {
                status = "LOW STOCK";
            }
            else
            {
                status = "In Stock";
            }

            Console.WriteLine($"{i + 1,-4} {p.Name,-20} ${p.Price,-11:F2} {p.Quantity,-10} {status}");
        }

        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"Total products: {productList.Count}");
    }

    // METHOD: Update stock quantity for a product
    static void UpdateStock()
    {
        Console.WriteLine("\n--- Update Stock ---");

        // CONTROL STRUCTURE: Check if inventory is empty
        if (productList.Count == 0)
        {
            Console.WriteLine("Inventory is empty. Add some products first.");
            return;
        }

        ViewInventory();

        Console.Write("\nEnter product number to update: ");
        int index;
        bool valid = int.TryParse(Console.ReadLine(), out index);

        // CONTROL STRUCTURE: Validate index
        if (!valid || index < 1 || index > productList.Count)
        {
            Console.WriteLine("Error: Invalid product number.");
            return;
        }

        Product selected = productList[index - 1];
        Console.WriteLine($"\nSelected: {selected.Name} | Current stock: {selected.Quantity}");
        Console.WriteLine("  1. Add stock (restock)");
        Console.WriteLine("  2. Remove stock (sold)");
        Console.Write("Enter option: ");
        string option = Console.ReadLine();

        Console.Write("Enter quantity: ");
        int amount;
        bool validAmount = int.TryParse(Console.ReadLine(), out amount);

        if (!validAmount || amount <= 0)
        {
            Console.WriteLine("Error: Please enter a valid amount greater than 0.");
            return;
        }

        // CONTROL STRUCTURE: if-else to add or subtract stock
        if (option == "1")
        {
            selected.Quantity += amount;
            Console.WriteLine($"\nSuccess! Added {amount} units. New stock: {selected.Quantity}");
        }
        else if (option == "2")
        {
            if (amount > selected.Quantity)
            {
                Console.WriteLine($"Error: Cannot remove {amount} units. Only {selected.Quantity} in stock.");
            }
            else
            {
                selected.Quantity -= amount;
                Console.WriteLine($"\nSuccess! Removed {amount} units. New stock: {selected.Quantity}");
            }
        }
        else
        {
            Console.WriteLine("Error: Invalid option. Choose 1 or 2.");
        }
    }

    // METHOD: Remove a product from inventory
    static void RemoveProduct()
    {
        Console.WriteLine("\n--- Remove Product ---");

        // CONTROL STRUCTURE: Check if inventory is empty
        if (productList.Count == 0)
        {
            Console.WriteLine("Inventory is empty. Nothing to remove.");
            return;
        }

        ViewInventory();

        Console.Write("\nEnter product number to remove: ");
        int index;
        bool valid = int.TryParse(Console.ReadLine(), out index);

        // CONTROL STRUCTURE: Validate index
        if (!valid || index < 1 || index > productList.Count)
        {
            Console.WriteLine("Error: Invalid product number.");
            return;
        }

        Product selected = productList[index - 1];

        // CONTROL STRUCTURE: Confirm deletion
        Console.Write($"\nAre you sure you want to remove '{selected.Name}'? (yes/no): ");
        string confirm = Console.ReadLine();

        if (confirm != null && confirm.ToLower() == "yes")
        {
            productList.RemoveAt(index - 1);
            Console.WriteLine($"\nSuccess! '{selected.Name}' has been removed from inventory.");
        }
        else
        {
            Console.WriteLine("\nCancelled. Product was not removed.");
        }
    }
}
