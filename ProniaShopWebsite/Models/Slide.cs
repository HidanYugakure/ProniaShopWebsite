using ProniaShopWebsite.Models.Base;

namespace ProniaShopWebsite.Models
{
    public class Slide:BaseEntity
    {
        public int Id { get; set; }
        public string SubTitle { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int Order { get; internal set; }
    }
}
