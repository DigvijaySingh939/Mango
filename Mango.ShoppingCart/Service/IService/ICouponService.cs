using Mango.ShoppingCartAPI.Models.Dtos;

namespace Mango.ShoppingCartAPI.Service.IService
{
    public interface ICouponService
    {
        Task<CouponDto> GetCoupon(string couponCode);
    }
}
