namespace ShopManagement.Services
{
    public class ShopService
    {
        private readonly ProductRepository _productRepository;

        public ShopService(ProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public List<Product> GetProducts()
        {
            return _productRepository.GetAll();
        }

        public void AddProduct(Product product)
        {
            _productRepository.Add(product);
        }

        public void DeleteProduct(int id)
        {
            _productRepository.Delete(id);
        }

        public void EditProduct(Product product)
        {
            _productRepository.Update(product);
        }
    }
}