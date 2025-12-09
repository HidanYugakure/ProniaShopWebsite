using ProniaShopWebsite.Models.Base;

namespace ProniaShopWebsite.Models
{
    public class ProductImage:BaseEntity
    {
        public bool? IsMain { get; set; }
        public string ImageUrl { get; set; }
        //Relations
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
