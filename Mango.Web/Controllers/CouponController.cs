using Mango.Web.Models;
using Mango.Web.Service.IService;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mango.Web.Controllers
{
    public class CouponController : Controller
    {

        private readonly ICouponService _couponService;
        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        public async Task<IActionResult> CouponIndex()
        {
            ResponseDto? responseDto = await _couponService.GetAllCouponsAsync();
            List<CouponDto> coupons = new();

            if (responseDto != null && responseDto.IsSuccess)
            {
                coupons = responseDto.GetResult<List<CouponDto>>() ?? new();                
            }
            else
            {
                TempData["error"] = responseDto?.ErrorMessage;
            }

            //TempData["success"] = "Index Page Loaded";
            return View(coupons);
        }

        public async Task<IActionResult> CouponCreate()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CouponCreate(CouponDto model)
        {
            if(ModelState.IsValid)
            {
                ResponseDto? responseDto = await _couponService.CreateCouponsAsync(model);
               
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = "Coupon created successfull";
                    return RedirectToAction(nameof(CouponIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.ErrorMessage;
                }
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CouponDelete(CouponDto couponDto)
        {
            ResponseDto? responseDto = await _couponService.DeleteCouponsAsync(couponDto.CouponId);

            if (responseDto != null && responseDto.IsSuccess)
            {
                TempData["success"] = "Coupon deleted successfull";
                return RedirectToAction(nameof(CouponIndex));
            }
            else
            {
                TempData["error"] = responseDto?.ErrorMessage;
            }

            return View(couponDto);
        }

        public async Task<IActionResult> CouponDelete(int couponId)
        {
            ResponseDto? responseDto = await _couponService.GetCouponByIdAsync(couponId);

            if (responseDto != null && responseDto.IsSuccess)
            {
                CouponDto? model = responseDto.GetResult<CouponDto>();
                return View(model);
            }
            else
            {
                TempData["error"] = responseDto?.ErrorMessage;
            }

            return NotFound();
        }
    }
}
