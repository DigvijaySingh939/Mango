using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mango.ShoppingCartAPI.Models;
using Mango.ShoppingCartAPI.Data;
using Mango.Services.Shared.Models;
using AutoMapper;
using System.Runtime.InteropServices.Marshalling;
using Mango.ShoppingCartAPI.Models.Dto;
using Microsoft.AspNetCore.Authorization;

[Route("api/coupons")]
[ApiController]
//[Authorize(Roles ="ADMIN")]
public class CouponAPIController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private ResponseDto _response;
    private IMapper _mapper;


    public CouponAPIController(ApplicationDbContext context, IMapper mapper)
    {
        _db = context;
        _mapper = mapper;
        _response = new ResponseDto();


    }

    // GET: api/Coupon
    [HttpGet]
    public async Task<ActionResult<ResponseDto>> GetAllCoupons()
    {
        try
        {
            IEnumerable<Coupon> objList = await _db.Coupons.ToListAsync();
            _response.Result = _mapper.Map<IEnumerable<CouponDto>>(objList);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest(_response);
        return Ok(_response);       
    }

    // GET: api/Coupon/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Coupon>> GetCouponById(int id)
    {
        try{
            var coupon = await _db.Coupons.FindAsync(id);
            if(coupon is null)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Coupon not found.";
                return NotFound(_response);
            }
            _response.Result = _mapper.Map<CouponDto>(coupon);           
        }
        catch(Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest(_response);
        return Ok(_response);

    }

    // GET: api/Coupon/5
    [HttpGet("GetByCode/{code}")]
    [AllowAnonymous]
    public async Task<ActionResult<Coupon>> GetCouponByCode(string code)
    {
        try
        {
            var coupon = await _db.Coupons.FirstOrDefaultAsync(c => c.CouponCode.ToLower() == code.ToLower());
            if (coupon is null)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Coupon not found.";
                return NotFound(_response);
            }
            _response.Result = _mapper.Map<CouponDto>(coupon);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest(_response);
        return Ok(_response);

    }


    // POST: api/Coupon
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<ResponseDto>> PostCoupon([FromBody] CouponDto couponDto)
    {
        try
        {
            if (couponDto.CouponId > 0)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "CouponId must be empty for creating a coupon.";
                return BadRequest(_response);
            }

            Coupon coupon = _mapper.Map<Coupon>(couponDto);
            _db.Coupons.Add(coupon);
            await _db.SaveChangesAsync();
            _response.Result = _mapper.Map<CouponDto>(coupon);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest(_response);
        return Ok(_response);
    }

    // PUT: api/Coupon/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut]
    public async Task<IActionResult> UpdateCoupon([FromBody] CouponDto couponDto)
    {
        try
        {
            Coupon coupon = _mapper.Map<Coupon>(couponDto);
            if (coupon.CouponId == 0)
            {
                _response.IsSuccess = false;
                _response.ErrorMessage = "Coupon Id is required for update.";
                return BadRequest(_response);
            }
            _db.Coupons.Update(coupon);
            await _db.SaveChangesAsync();

            _response.Result = _mapper.Map<CouponDto>(coupon);
        }
        catch (Exception ex)
        {
            _response.IsSuccess = false;
            _response.ErrorMessage = ex.Message;
        }
        if (!_response.IsSuccess) return BadRequest(_response);
        return Ok(_response);
    }

    // DELETE: api/Coupon/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCoupon(int? id)
    {
        try
        {
            var coupon = await _db.Coupons.FindAsync(id);
            if (coupon == null)
            {
                _response.IsSuccess=false;
                _response.ErrorMessage = "Coupon not found.";
                return NotFound(_response);
            }
            _db.Coupons.Remove(coupon);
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
