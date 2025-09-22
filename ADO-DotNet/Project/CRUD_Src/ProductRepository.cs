namespace ShopManagement.DataAccess
{
    public class ProductRepository
    {
        private readonly SqlConnection _connection;

        public ProductRepository(string connectionString)
        {
            _connection = new SqlConnection(connectionString);
        }

        public List<Product> GetAll()
        {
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

        public void Add(Product product)
        {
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

        public void Delete(int id)
        {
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

        public void Update(Product product)
        {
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
}