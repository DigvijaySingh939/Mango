using Mango.Web.Models;
using Mango.Web.Service.IService;
using Mango.Web.Utility;

namespace Mango.Web.Service
{
    public class CouponService : ICouponService
    {
        private readonly IBaseService _baseService;
        public CouponService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDto?> CreateCouponsAsync(CouponDto couponDto)
        {
            string? API_BASE_URL = SD.CouponAPIBase;
            string FULL_RUL = $"{API_BASE_URL}/api/coupons";

            return await _baseService.SendAsync(
                new RequestDto
                {
                    ApiType = Utility.SD.ApiType.POST,
                    Data = couponDto,
                    Url = SD.CouponAPIBase + "/api/coupons"
                });
         }

        public async Task<ResponseDto?> DeleteCouponsAsync(int id)
        {
            return await _baseService.SendAsync(
                new RequestDto
                {
                    ApiType = Utility.SD.ApiType.DELETE,
                    Data = id,
                    Url = SD.CouponAPIBase + "/api/coupons/" +id
                });
        }

        public async Task<ResponseDto?> GetAllCouponsAsync()
        {
            return await _baseService.SendAsync(
                new RequestDto
                {
                    ApiType = Utility.SD.ApiType.GET,
                    Url = SD.CouponAPIBase + "/api/coupons" 
                });
        }

        public async Task<ResponseDto> GetCouponByCodeAsync(string code)
        {
            return await _baseService.SendAsync(
               new RequestDto
               {
                   ApiType = Utility.SD.ApiType.GET,
                   Url = SD.CouponAPIBase + "/api/coupons/GetByCode/"+code
               });
        }

        public async Task<ResponseDto?> GetCouponByIdAsync(int id)
        {
            return await _baseService.SendAsync(
               new RequestDto
               {
                   ApiType = Utility.SD.ApiType.GET,
                   Url = SD.CouponAPIBase + "/api/coupons/" + id
               });
        }

        public async Task<ResponseDto?> UpdateCouponsAsync(CouponDto couponDto)
        {
            return await _baseService.SendAsync(
                new RequestDto
                {
                    ApiType = Utility.SD.ApiType.PUT,
                    Data=couponDto,
                    Url = SD.CouponAPIBase + "/api/coupons/" 
                });
        }
    }
}
