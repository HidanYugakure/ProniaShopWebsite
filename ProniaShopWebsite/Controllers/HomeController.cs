using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProniaShopWebsite.DAL;
using ProniaShopWebsite.Models;
using ProniaShopWebsite.ViewModels;

namespace ProniaShopWebsite.Controllers
{
    public class HomeController: Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
           _context = context; // Dependency Injection yaratma isi ucun
        }

        public async Task<IActionResult> Index()
        {
            List<Slide> slides = await _context.Slides
                .OrderBy(s => s.Order)
                .Take(3)
                .ToListAsync(); 

            List<Product> products = await _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .Take(8)
                .Include(p => p.ProductImages.Where(pi=>pi.IsMain != null))
                .ToListAsync();

            HomeVM homeVM = new HomeVM
            {
                Slides = slides,
                Products = products
            };

        

            return View(homeVM);
        }
    }
}
