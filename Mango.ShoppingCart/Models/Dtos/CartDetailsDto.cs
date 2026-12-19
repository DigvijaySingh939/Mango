using Mango.ShoppingCartAPI.Models.Dtos;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mango.ShoppingCartAPI.Models.Dtos
{
    public class CartDetailsDto
    {       
        public int CartDetailsId { get; set; }

        public int CartHeaderId { get; set; }
        
        public CartHeaderDto? CartHeader { get; set; }

        public int ProductId { get; set; }
                
        public ProductDto? Product { get; set; }

        public int Count { get; set; }
    }
}
