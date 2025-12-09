using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaShopWebsite.DAL;
using ProniaShopWebsite.Models;
using ProniaShopWebsite.ViewModels;

namespace ProniaShopWebsite.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;

        public ShopController(AppDbContext context)
        {
           _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task <IActionResult> Details(int? id)
        {
            if (id is null || id < 1)
                return BadRequest();

            Product? product = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
                
            
            if (product is null) 
            {
                return NotFound();
            }

            List<Product> products = await _context.Products
                .Where(p => p.CategoryId != product.CategoryId && p.Id!=id)
                .Include(p => p.ProductImages.Where(pi=>pi.IsMain!=null))
                .Include(p => p.Category)
                .ToListAsync();

            DetailsVM detailsVM = new DetailsVM
            {
               Product = product,
               RelatedProducts = products
            };


            return View(detailsVM);
        }
    }
}
