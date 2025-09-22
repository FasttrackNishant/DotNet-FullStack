using System;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace ShopManagement
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public DateTime ExpiryDate { get; set; }
    }

    public class ShopService
    {
        private readonly SqlConnection _connection;

        public ShopService(string connectionString)
        {
            _connection = new SqlConnection(connectionString);
        }

        public List<Product> GetProducts()
        {
            // Retrieves all products from the database
            try
            {
                using (SqlCommand command = new SqlCommand("SELECT Id, Name, Price, Stock, ExpiryDate FROM Products", _connection))
                {
                    _connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    List<Product> products = new List<Product>();

                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            Id = (int)reader["Id"],
                            Name = reader["Name"].ToString(),
                            Price = (decimal)reader["Price"],
                            Stock = (int)reader["Stock"],
                            ExpiryDate = (DateTime)reader["ExpiryDate"]
                        });
                    }

                    reader.Close();
                    return products;
                }
            }
            catch (Exception ex)
            {
                // Log the exception (e.g., using a logging framework)
                Console.WriteLine("Error retrieving products: " + ex.Message);
                throw;
            }
            finally
            {
                _connection.Close();
            }
        }

        public void AddProduct(Product product)
        {
            // Adds a new product to the database
            try
            {
                using (SqlCommand command = new SqlCommand("INSERT INTO Products (Name, Price, Stock, ExpiryDate) VALUES (@Name, @Price, @Stock, @ExpiryDate)", _connection))
                {
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Stock", product.Stock);
                    command.Parameters.AddWithValue("@ExpiryDate", product.ExpiryDate);

                    _connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine("Error adding product: " + ex.Message);
                throw;
            }
            finally
            {
                _connection.Close();
            }
        }

        public void DeleteProduct(int id)
        {
            // Deletes a product from the database by its ID
            try
            {
                using (SqlCommand command = new SqlCommand("DELETE FROM Products WHERE Id = @Id", _connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    _connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine("Error deleting product: " + ex.Message);
                throw;
            }
            finally
            {
                _connection.Close();
            }
        }

        public void EditProduct(Product product)
        {
            // Updates an existing product in the database
            try
            {
                using (SqlCommand command = new SqlCommand("UPDATE Products SET Name = @Name, Price = @Price, Stock = @Stock, ExpiryDate = @ExpiryDate WHERE Id = @Id", _connection))
                {
                    command.Parameters.AddWithValue("@Id", product.Id);
                    command.Parameters.AddWithValue("@Name", product.Name);
                    command.Parameters.AddWithValue("@Price", product.Price);
                    command.Parameters.AddWithValue("@Stock", product.Stock);
                    command.Parameters.AddWithValue("@ExpiryDate", product.ExpiryDate);

                    _connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine("Error updating product: " + ex.Message);
                throw;
            }
            finally
            {
                _connection.Close();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "YourConnectionStringHere"; // Replace with your actual connection string

            ShopService shopService = new ShopService(connectionString);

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
                        // View all products
                        List<Product> products = shopService.GetProducts();
                        Console.WriteLine("Product List:");
                        foreach (Product product in products)
                        {
                            Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price}, Stock: {product.Stock}, Expiry Date: {product.ExpiryDate}");
                        }
                        break;
                    case 2:
                        // Add a new product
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
                        // Delete a product
                        Console.Write("Enter product ID to delete: ");
                        int idToDelete = int.Parse(Console.ReadLine());
                        shopService.DeleteProduct(idToDelete);
                        Console.WriteLine("Product deleted successfully.");
                        break;
                    case 4:
                        // Edit an existing product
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
            } while (choice != 5);
        }
    }
}