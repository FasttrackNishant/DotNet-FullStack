using System;
using System.Collections.Generic;
using Product_Shop.Models;
using Product_Shop.Services;

namespace Product_Shop
{
    class Program
    {
        static void Main(string[] args)
        {

            string connectionString = "Data Source=YISC1100941LT\\SQLEXPRESS;Initial Catalog=crud_project;Integrated Security=true;trustservercertificate=true";

            // Object service to initialize connection
            ShopService shopService = new ShopService(connectionString);

            Console.WriteLine("Welcome To Retail Shop");
            int choice;
            Console.WriteLine("Select action from below");
            try
            {

                do
                {
                    Console.WriteLine("1. View Products");
                    Console.WriteLine("2. Add Product");
                    Console.WriteLine("3. Edit Product Details");
                    Console.WriteLine("4. Remove Product");
                    Console.WriteLine("5. View Expired Products");
                    Console.WriteLine("6. Exit");
                    choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("List of Products:");
                            List<Product> products = shopService.GetProducts();
                            foreach (Product product in products)
                            {
                                Console.WriteLine($" Name: {product.name}, Price: {product.price}, Stock: {product.stock}, Expiry Date: {product.expirydate}");
                            }
                            break;
                        case 2:
                            Console.WriteLine("Enter Details of New Product");
                            Console.Write("Enter product name: ");
                            string newName = Console.ReadLine();
                            Console.Write("Enter product price: ");
                            decimal newPrice = decimal.Parse(Console.ReadLine());
                            Console.Write("Enter product stock: ");
                            int newStock = int.Parse(Console.ReadLine());
                            Console.Write("Enter product expiry date (YYYY-MM-DD): ");
                            DateTime newExpiryDate = DateTime.Parse(Console.ReadLine());

                            Product newProduct = new Product { name = newName, price = newPrice, stock = newStock, expirydate = newExpiryDate };

                            shopService.addNewProduct(newProduct);
                            Console.WriteLine("Product Added Successfully");
                            break;

                        case 3:
                            Console.WriteLine("Enter Id for the Product to Edit");
                            int id = Convert.ToInt32(Console.ReadLine());
                            Product productToEdit = shopService.GetProductById(id);
                            Console.WriteLine($"{productToEdit}");
                            Console.WriteLine("Enter New Details of Product");
                            Console.Write("Enter product name: ");
                            string editName = Console.ReadLine();
                            Console.Write("Enter product price: ");
                            decimal editPrice = decimal.Parse(Console.ReadLine());
                            Console.Write("Enter product stock: ");
                            int editStock = int.Parse(Console.ReadLine());
                            Console.Write("Enter product expiry date (YYYY-MM-DD): ");
                            DateTime editExpiryDate = DateTime.Parse(Console.ReadLine());

                            Product editedProduct = new Product { id = id, name = editName, price = editPrice, stock = editStock, expirydate = editExpiryDate };

                            shopService.UpdateProduct(editedProduct);
                            Console.WriteLine("Product Updated Successfully");
                            break;

                        case 4:
                            Console.WriteLine("Enter Id to Remove the Product");
                            int idToDelete = int.Parse(Console.ReadLine());
                            bool result = shopService.DeleteProduct(idToDelete);
                            if (result)
                                Console.WriteLine("Product deleted successfully.");
                            else
                                Console.WriteLine("Failed to Delete Product");
                            break;

                        case 5:
                            Console.WriteLine("Expired Products:");
                            List<Product> expiredProducts = shopService.GetExpiredProducts();
                            foreach (Product product in expiredProducts)
                            {
                                Console.WriteLine($" Name: {product.name}, Price: {product.price}, Stock: {product.stock}, Expiry Date: {product.expirydate}");
                            }
                            break;



                        case 6:
                            Console.WriteLine("Thank you! Visit Again");
                            break;
                    }



                } while (choice != 6);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"OOPs! Something Went Wrong ! {ex.Message}");


            }
        }
    }
}
