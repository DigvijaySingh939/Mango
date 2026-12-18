using Mango.Web.Models;
using Mango.Web.Service.IService;
using Mango.Web.Utility;

namespace Mango.Web.Service
{
    public class ProductService : IProductService
    {
        private readonly IBaseService _baseService;
        public ProductService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> CreateProductsAsync(ProductDto couponDto)
        {
            string? API_BASE_URL = SD.ProductAPIBase;
            string FULL_RUL = $"{API_BASE_URL}/api/products";

            return await _baseService.SendAsync(
                new RequestDto
                {
                    ApiType = Utility.SD.ApiType.POST,
                    Data = couponDto,
                    Url = SD.ProductAPIBase + "/api/products",
                    ContentType=SD.ContentType.MultipartFromData
                });
         }

        public async Task<ResponseDto?> DeleteProductsAsync(int id)
        {
            return await _baseService.SendAsync(
                new RequestDto
                {
                    ApiType = Utility.SD.ApiType.DELETE,
                    Data = id,
                    Url = SD.ProductAPIBase + "/api/products/" +id
                });
        }

        public async Task<ResponseDto?> GetAllProductsAsync()
        {
            return await _baseService.SendAsync(
                new RequestDto
                {
                    ApiType = Utility.SD.ApiType.GET,
                    Url = SD.ProductAPIBase + "/api/products" 
                });
        }        

        public async Task<ResponseDto?> GetProductByIdAsync(int id)
        {
            return await _baseService.SendAsync(
               new RequestDto
               {
                   ApiType = Utility.SD.ApiType.GET,
                   Url = SD.ProductAPIBase + "/api/products/" + id
               });
        }

        public async Task<ResponseDto?> UpdateProductsAsync(ProductDto couponDto)
        {
            return await _baseService.SendAsync(
                new RequestDto
                {
                    ApiType = Utility.SD.ApiType.PUT,
                    Data=couponDto,
                    Url = SD.ProductAPIBase + "/api/products/" ,
                    ContentType = SD.ContentType.MultipartFromData
                });
        }
    }
}
