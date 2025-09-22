namespace ShopManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "YourConnectionStringHere"; // Replace with your actual connection string

            using (var serviceProvider = new ServiceCollection()
                .AddSingleton<ProductRepository>(new ProductRepository(connectionString))
                .AddSingleton<ShopService>()
                .BuildServiceProvider())
            {
                var shopService = serviceProvider.GetRequiredService<ShopService>();

                int choice;

                do
                {
                    Console.WriteLine("Menu:");
                    Console.WriteLine("1. View Products");
                    Console.WriteLine("2. Add Product");
                    Console.WriteLine("3. Delete Product");
                    Console.WriteLine("4. Edit Product");
                    Console.WriteLine("5. Exit");
                    Console.Write("Enter your choice: ");
                    choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            List<Product> products = shopService.GetProducts();
                            Console.WriteLine("Product List:");
                            foreach (Product product in products)
                            {
                                Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price}, Stock: {product.Stock}, Expiry Date: {product.ExpiryDate}");
                            }
                            break;
                        case 2:
                            Console.Write("Enter product name: ");
                            string name = Console.ReadLine();
                            Console.Write("Enter product price: ");
                            decimal price = decimal.Parse(Console.ReadLine());
                            Console.Write("Enter product stock: ");
                            int stock = int.Parse(Console.ReadLine());
                            Console.Write("Enter product expiry date (YYYY-MM-DD): ");
                            DateTime expiryDate = DateTime.Parse(Console.ReadLine());

                            Product newProduct = new Product
                            {
                                Name = name,
                                Price = price,
                                Stock = stock,
                                ExpiryDate = expiryDate
                            };

                            shopService.AddProduct(newProduct);
                            Console.WriteLine("Product added successfully.");
                            break;
                        case 3:
                            Console.Write("Enter product ID to delete: ");
                            int idToDelete = int.Parse(Console.ReadLine());
                            shopService.DeleteProduct(idToDelete);
                            Console.WriteLine("Product deleted successfully.");
                            break;
                        case 4:
                            Console.Write("Enter product ID to edit: ");
                            int idToEdit = int.Parse(Console.ReadLine());

                            // Find the product to edit
                            Product productToEdit = shopService.GetProducts().FirstOrDefault(p => p.Id == idToEdit);

                            if (productToEdit != null)
                            {
                                Console.Write("Enter new product name: ");
                                productToEdit.Name = Console.ReadLine();
                                Console.Write("Enter new product price: ");
                                productToEdit.Price = decimal.Parse(Console.ReadLine());
                                Console.Write("Enter new product stock: ");
                                productToEdit.Stock = int.Parse(Console.ReadLine());
                                Console.Write("Enter new product expiry date (YYYY-MM-DD): ");
                                productToEdit.ExpiryDate = DateTime.Parse(Console.ReadLine());

                                shopService.EditProduct(productToEdit);
                                Console.WriteLine("Product edited successfully.");
                            }
                            else
                            {
                                Console.WriteLine("Product not found.");
                            }
                            break;
                        case 5:
                            Console.WriteLine("Exiting...");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please try again.");
                            break;
                    }
                } while (choice 1  != 5);
            }
        }
    }
}