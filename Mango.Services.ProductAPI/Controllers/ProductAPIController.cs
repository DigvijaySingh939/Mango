using AutoMapper;
using Mango.ProductAPI.Data;
using Mango.ProductAPI.Models;
using Mango.ProductAPI.Models.Dtos;
using Mango.Services.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mango.ProductAPI.Controllers
{
    [Route("api/products")]
    [ApiController]   
    public class ProductAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private ResponseDto _response;
        private IMapper _mapper;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductAPIController(ApplicationDbContext context, IMapper mapper, IWebHostEnvironment webHostEnvironment)
        {
            _db = context;
            _mapper = mapper;
            _response = new ResponseDto();
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: api/Product
        [HttpGet]
        public async Task<ActionResult<ResponseDto>> GetAllProducts()
        {
            try
            {
                IEnumerable<Product> objList = await _db.Products.ToListAsync();
                _response.Result = objList.Select(MapProductToProductDto);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }
            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        // GET: api/Product/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            try
            {
                var product = await _db.Products.FindAsync(id);
                if (product is null)
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "Product not found.";
                    return NotFound(_response);
                }
                _response.Result = MapProductToProductDto(product);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }
            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);

        }     


        // POST: api/Product
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ResponseDto>> CreateProduct([FromForm] ProductDto productDto)
        {
            try
            {
                if (productDto.ProductId > 0)
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "ProductId must be empty for creating a product.";
                    return BadRequest(_response);
                }

                Product product = _mapper.Map<Product>(productDto);
                product.Description = productDto.Description ?? string.Empty;
                _db.Products.Add(product);
                await _db.SaveChangesAsync();
                if(productDto.Image != null)
                {
                    product.ImageFileName = await SaveProductImageAsync(productDto.Image);
                    await _db.SaveChangesAsync();
                }

                _response.Result = MapProductToProductDto(product);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }
            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        // PUT: api/Product/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProduct([FromForm] ProductDto productDto)
        {
            try
            {
                //Product product = _mapper.Map<Product>(productDto);
                Product? product = await _db.Products.FindAsync(productDto.ProductId);
                if (product == null || product?.ProductId == 0)
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "Product not found.";
                    return BadRequest(_response);
                }

                product.Name = productDto.Name;
                product.Price = productDto.Price;
                product.Description = productDto.Description ?? string.Empty;
                product.CategoryName = productDto.CategoryName;
                if(productDto.Image !=null)
                {
                    DeleteProductImage(product);
                    product.ImageFileName = await SaveProductImageAsync(productDto.Image);
                }
                await _db.SaveChangesAsync();
                _response.Result = MapProductToProductDto(product);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }
            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        // DELETE: api/Product/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int? id)
        {
            try
            {
                var product = await _db.Products.FindAsync(id);
                if (product == null)
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "Product not found.";
                    return NotFound(_response);
                }
                DeleteProductImage(product);
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }
            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        private ProductDto MapProductToProductDto(Product product)
        {
            var productDto = _mapper.Map<ProductDto>(product);
            if(!string.IsNullOrEmpty(product.ImageFileName))
            {
                var baseUrl = $"{Request.Scheme}://{Request.Host.Value}{Request.PathBase.Value}";
                productDto.ImageUrl = $"{baseUrl}/ProductImages/{product.ImageFileName}";
            }
            return productDto;
        }

        private async Task<string> SaveProductImageAsync(IFormFile image)
        {
            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            string productPath = Path.Combine(_webHostEnvironment.WebRootPath, "ProductImages");

            Directory.CreateDirectory(productPath);

            var filePath = Path.Combine(productPath, fileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }
            return fileName;
        }

        private void DeleteProductImage(Product product)
        {
            if(!string.IsNullOrEmpty(product.ImageFileName))
            {
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "ProductImages", product.ImageFileName);
                if(System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                product.ImageFileName = null;
            }
        }
    }
}
