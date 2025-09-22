namespace ShopManagement.Tests
{
    [TestClass]
    public class ProductRepositoryTests
    {
        private ProductRepository _repository;
        private SqlConnection _connection;

        [TestInitialize]
        public void Initialize()
        {
            // Replace "YourConnectionStringHere" with your actual connection string
            _connection = new SqlConnection("YourConnectionStringHere");
            _repository = new ProductRepository(_connection);

            // Create a test database or clean up existing data before each test
            // ... (use scripts or other methods to ensure a clean test environment)
        }

        [TestCleanup]
        public void Cleanup()
        {
            // Clean up any test data or changes made to the database
            // ... (use scripts or other methods to restore the original state)
            _connection.Dispose();
        }

        [TestMethod]
        public void GetAll_ReturnsAllProducts()
        {
            // Arrange
            // Create some test products in the database

            // Act
            List<Product> products = _repository.GetAll();

            // Assert
            Assert.IsNotNull(products);
            Assert.AreEqual(// Expected number of products, adjust as needed, products.Count);
        }

        [TestMethod]
        public void Add_AddsNewProduct()
        {
            // Arrange
            Product newProduct = new Product
            {
                Name = "Test Product",
                Price = 10.99m,
                Stock = 100,
                ExpiryDate = DateTime.Now.AddDays(30)
            };

            // Act
            _repository.Add(newProduct);

            // Assert
            // Verify that the product was added to the database (e.g., by querying the database and checking the count)
        }

        [TestMethod]
        public void Delete_DeletesExistingProduct()
        {
            // Arrange
            // Create a test product in the database and get its ID

            // Act
            _repository.Delete(productId);

            // Assert
            // Verify that the product was deleted from the database (e.g., by querying the database and checking if it exists)
        }

        [TestMethod]
        public void Update_UpdatesExistingProduct()
        {
            // Arrange
            // Create a test product in the database and get its ID

            // Act
            // Update the product's properties

            // Assert
            // Verify that the product was updated in the database (e.g., by querying the database and checking the updated values)
        }
    }
}