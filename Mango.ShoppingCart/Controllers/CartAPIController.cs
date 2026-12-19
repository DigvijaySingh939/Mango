using AutoMapper;
using Mango.MessageBus;
using Mango.Services.Shared.Models;
using Mango.ShoppingCartAPI.Data;
using Mango.ShoppingCartAPI.Models;
using Mango.ShoppingCartAPI.Models.Dtos;
using Mango.ShoppingCartAPI.Service;
using Mango.ShoppingCartAPI.Service.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mango.ShoppingCartAPI.Controllers
{
    [Route("api/carts")]
    [ApiController]
    public class CartAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private ResponseDto _response;
        private IMapper _mapper;

        private IProductService _productService;
        private ICouponService _couponService;
        private readonly IMessageBus _messageBus;
        private readonly IConfiguration _configuration;

        public CartAPIController(ApplicationDbContext context, IMapper mapper, IProductService productService
            , ICouponService couponService, IMessageBus messageBus, IConfiguration configuration) 
        {
            _db = context;
            _mapper = mapper;
            _response = new ResponseDto();
            _productService = productService;
            _couponService = couponService;
            _messageBus = messageBus;
            _configuration = configuration;
        }

        [HttpGet("GetCart/{userId}", Name = "GetCart")]
        public async Task<ActionResult<ResponseDto>> GetCart(string userId)
        {
            try
            {
                var cartHeaderFromDb = await _db.CartHeaders.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId);
                if (cartHeaderFromDb == null)
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "Cart header not found for the user.";
                    return BadRequest(_response);
                }
                else
                {
                    CartDto cartDto = new CartDto
                    {
                        CartHeader = _mapper.Map<CartHeaderDto>(cartHeaderFromDb),
                        CartDetails = _mapper.Map<List<CartDetailsDto>>(await _db.CartDetails.AsNoTracking().Where(u => u.CartHeaderId == cartHeaderFromDb.CartHeaderId).ToListAsync())
                    };

                    IEnumerable<ProductDto> productDto = await _productService.GetProducts();
                    foreach(var item in cartDto.CartDetails)
                    {
                        item.Product = productDto.FirstOrDefault(p => p.ProductId == item.ProductId);
                        if(item.Product != null)
                        {
                            cartDto.CartHeader.CartTotal += (item.Count * item.Product.ProductId);
                        }
                    }

                    //Apply coupon
                    if(!string.IsNullOrEmpty(cartDto.CartHeader.CouponCode))
                    {
                        CouponDto coupon = await _couponService.GetCoupon(cartDto.CartHeader.CouponCode);
                        if(coupon != null && cartDto.CartHeader.CartTotal > coupon.MinAmount)
                        {
                            cartDto.CartHeader.CartTotal -= coupon.DiscountAmount;
                            cartDto.CartHeader.Discount = coupon.DiscountAmount;
                        }
                    }

                    _response.Result = cartDto;
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }

            if (!_response.IsSuccess) return BadRequest(_response);
            
            return Ok(_response);
        }


        [HttpPost("ApplyCoupon", Name = "ApplyCoupon")]
        public async Task<ActionResult<ResponseDto>> ApplyCoupon([FromBody] CartDto cartDto)
        {
            try
            {
                var cartHeaderFromDb = await _db.CartHeaders.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == cartDto.CartHeader.UserId);
               if(cartHeaderFromDb != null)
                {
                    cartHeaderFromDb.CouponCode = cartDto.CartHeader.CouponCode;
                    _db.CartHeaders.Update(cartHeaderFromDb);
                    await _db.SaveChangesAsync();
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "Cart header not found for the user.";
                    return BadRequest(_response);
                }


                _response.Result = cartDto;           
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }
            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        [HttpPost("CartUpsert", Name = "CartUpsert")]
        public async Task<ActionResult<ResponseDto>> CartUpsert([FromBody] CartDto cartDto)
        {
            try
            {
                if (cartDto != null && cartDto.CartHeader != null && cartDto.CartHeader.UserId != null
                    && cartDto.CartDetails != null && cartDto.CartDetails.Count()>0)
                {
                    var cartHeaderFromDb = await _db.CartHeaders.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == cartDto.CartHeader.UserId);
                    var cartDetailsDto = cartDto.CartDetails.First();
                    if (cartHeaderFromDb== null)
                    {
                        CartHeader cartHeader = _mapper.Map<CartHeader>(cartDto.CartHeader);
                        CartDetails cartDetails = _mapper.Map<CartDetails>(cartDetailsDto);
                        cartDetails.CartHeader = cartHeader;
                        _db.CartDetails.Add(cartDetails);
                        await _db.SaveChangesAsync();
                    }
                    else
                    {
                        var cartDetailsFromDb = await _db.CartDetails.AsNoTracking()
                            .FirstOrDefaultAsync(u => u.ProductId == cartDetailsDto.ProductId
                            && u.CartHeaderId == cartHeaderFromDb.CartHeaderId);
                        if(cartDetailsFromDb == null)
                        {
                            cartDetailsDto.CartHeaderId = cartHeaderFromDb.CartHeaderId;
                            _db.CartDetails.Add(_mapper.Map<CartDetails>(cartDetailsDto));
                            await _db.SaveChangesAsync();
                        }
                        else
                        {
                            cartDetailsDto.Count += cartDetailsFromDb.Count;
                            cartDetailsDto.CartHeaderId = cartHeaderFromDb.CartHeaderId;
                            cartDetailsDto.CartDetailsId = cartDetailsFromDb.CartDetailsId;
                            if(cartDetailsDto.Count <= 0)
                            {
                                _db.CartDetails.Remove(_mapper.Map<CartDetails>(cartDetailsDto));
                            }
                            else
                            {
                                _db.CartDetails.Update(_mapper.Map<CartDetails>(cartDetailsDto));
                            }
                                                        
                            await _db.SaveChangesAsync();
                        }
                    }
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "Invalid cart data.";
                    return BadRequest(_response);
                }

                _response.Result = cartDto;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }
            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        [HttpPost("RemoveCartDetails", Name = "RemoveCartDetails")]
        public async Task<ActionResult<ResponseDto>> RemoveCartDetails([FromBody] int cartDetailsId)
        {
            try
            {
                CartDetails cartDetails = await _db.CartDetails.FirstOrDefaultAsync(u => u.CartDetailsId == cartDetailsId);

                if (cartDetails != null)
                {
                    _db.CartDetails.Remove(cartDetails);
                    await _db.SaveChangesAsync();
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.ErrorMessage = "Cart details not found for the user.";
                    return BadRequest(_response);
                }

                _response.Result = true;
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = ex.Message;
            }
            if (!_response.IsSuccess) return BadRequest(_response);
            return Ok(_response);
        }

        [HttpPost("EmailCartRequest", Name = "EmailCartRequest")]
        public async Task<ActionResult<ResponseDto>> EmailCartRequest([FromBody] CartDto cartDto)
        {
            try
            {
                await _messageBus.PublishMesage(_configuration.GetValue<string>("TopicAndQueueNames:EmailShoppingCartQueue"), cartDto);

                _response.Result = true;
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
