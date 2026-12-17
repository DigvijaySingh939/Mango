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


        public ProductAPIController(ApplicationDbContext context, IMapper mapper)
        {
            _db = context;
            _mapper = mapper;
            _response = new ResponseDto();


        }

        // GET: api/Product
        [HttpGet]
        public async Task<ActionResult<ResponseDto>> GetAllProducts()
        {
            try
            {
                IEnumerable<Product> objList = await _db.Products.ToListAsync();
                _response.Result = _mapper.Map<IEnumerable<ProductDto>>(objList);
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
                _response.Result = _mapper.Map<ProductDto>(product);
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
        public async Task<ActionResult<ResponseDto>> PostProduct([FromBody] ProductDto productDto)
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
                _db.Products.Add(product);
                await _db.SaveChangesAsync();
                _response.Result = _mapper.Map<ProductDto>(product);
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
        public async Task<IActionResult> UpdateProduct([FromBody] ProductDto productDto)
        {
            try
            {
                Product product = _mapper.Map<Product>(productDto);
                if (product.ProductId == 0)
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "Product Id is required for update.";
                    return BadRequest(_response);
                }
                _db.Products.Update(product);
                await _db.SaveChangesAsync();

                _response.Result = _mapper.Map<ProductDto>(product);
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
    }
}
