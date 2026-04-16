using System;

class Product
{
    
    public int Id;
    public string Name;
    public double Price;
    public int RemainingStock;


    
    public void DisplayProduct()
    {
       
        Console.ForegroundColor = ConsoleColor. Red;
        Console.WriteLine($"{Id}. {Name} - ₱{Price} (Stock: {RemainingStock})");
    }

    public double GetItemTotal(int quantity)
    {
        return Price * quantity;
    }

    public bool HasEnoughStock(int quantity)
    {
        return quantity <= RemainingStock;
    }

    public void DeductStock(int quantity)
    {
        RemainingStock -= quantity;
    }
}

class CartItem
{
    public Product Product;
    public int Quantity;
    public double Subtotal;
}

class Program
{
    static void Main()

    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Product[] products = new Product[]
        {
            

        new Product { Id = 1, Name = "Laptop", Price = 1500, RemainingStock = 5 },
            new Product { Id = 2, Name = "Mouse", Price = 500, RemainingStock = 10 },
            new Product { Id = 3, Name = "Keyboard", Price = 1500, RemainingStock = 7 },
            new Product { Id = 4, Name = "lapis", Price = 200, RemainingStock = 23 },
            new Product { Id = 5, Name = "pangpwet", Price = 10, RemainingStock = 34 }

        };

        CartItem[] cart = new CartItem[10];
        int cartCount = 0;

        bool continueShopping = true;

        while (continueShopping)
        {
            Console.WriteLine("\n=== STORE MENU ===");
            foreach (var product in products)
            {
                product.DisplayProduct();
            }

            // Ask for product number
            Console.Write("Enter product number: ");
            if (!int.TryParse(Console.ReadLine(), out int productChoice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }

            if (productChoice < 1 || productChoice > products.Length)
            {
                Console.WriteLine("Invalid product number.");
                continue;
            }

            Product selectedProduct = products[productChoice - 1];

            if (selectedProduct.RemainingStock == 0)
            {
                Console.WriteLine("Product is out of stock.");
                continue;
            }

            // Ask for quantity
            Console.Write("Enter quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Invalid quantity.");
                continue;
            }

            if (!selectedProduct.HasEnoughStock(quantity))
            {
                Console.WriteLine("Not enough stock available.");
                continue;
            }

            // Check if already in cart
            bool found = false;
            for (int i = 0; i < cartCount; i++)
            {
                if (cart[i].Product.Id == selectedProduct.Id)
                {
                    cart[i].Quantity += quantity;
                    cart[i].Subtotal = cart[i].Product.GetItemTotal(cart[i].Quantity);
                    found = true;
                    break;
                }
            }

            // Add new item
            if (!found)
            {
                if (cartCount >= cart.Length)
                {
                    Console.WriteLine("Cart is full.");
                    continue;
                }

                cart[cartCount] = new CartItem
                {
                    Product = selectedProduct,
                    Quantity = quantity,
                    Subtotal = selectedProduct.GetItemTotal(quantity)
                };
                cartCount++;
            }

            // Deduct stock
            selectedProduct.DeductStock(quantity);

            Console.WriteLine("Item added to cart!");

            // Continue?
            Console.Write("Do you want to add more items? (Y/N): ");
            string choice = Console.ReadLine().ToUpper();

            if (choice != "Y")
            {
                continueShopping = false;
            }
        }

        // Compute totals
        double grandTotal = 0;

        Console.WriteLine("\n========= RECEIPT ==========");
        for (int i = 0; i < cartCount; i++)
        {
            Console.WriteLine($"{cart[i].Product.Name} x{cart[i].Quantity} = ₱{cart[i].Subtotal}");
            grandTotal += cart[i].Subtotal;
        }

        double discount = 0;
        if (grandTotal >= 5000)
        {
            discount = grandTotal * 0.10;
        }

        double finalTotal = grandTotal - discount;

        Console.WriteLine($"\nGrand Total: ₱{grandTotal}");
        Console.WriteLine($"Discount: ₱{discount}");
        Console.WriteLine($"Final Total: ₱{finalTotal}");

        // Show updated stock
        Console.WriteLine("\n=== UPDATED STOCK ===");
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Name}: {product.RemainingStock}");
        }

        Console.WriteLine("\nThank you for shopping!");
    }
}