using Mango.ShoppingCartAPI.Models.Dtos;

namespace Mango.ShoppingCartAPI.Service.IService
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetProducts();
    }
}
