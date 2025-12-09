using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using ProniaShopWebsite.DAL;
using ProniaShopWebsite.Migrations;
using ProniaShopWebsite.Models;
using Slide = ProniaShopWebsite.Models.Slide;


namespace ProniaShopWebsite.Areas.Moderator.Controllers
{
    [Area("Admin")]
    public class SlideController : Controller
    {
        private AppDbContext _context;

        public SlideController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Slide> slides = await _context.Slides.ToListAsync();
            return View(slides);
        }
        //Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Slide slide)
        {
            if (!ModelState.IsValid)
            {
                return View(slide);
            }

            bool isOrderExists = await _context.Slides
                .AnyAsync(s => s.Order == slide.Order);

            if (isOrderExists)
            {
                ModelState.AddModelError(nameof(Slide.Order), $"{slide.Order} this order already exists");
                return View(slide);
            }

            slide.CreatedAt = DateTime.Now;
            _context.Slides.Add(slide);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        //Update

        [HttpPost]
        public async Task<IActionResult> Update(int? id,Slide slide)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            bool result =await _context.Slides.AnyAsync(s => s.Order == slide.Order && s.Id !=id);
            if (result)
            {
            ModelState.AddModelError(nameof(Slide.Order), $"{slide.Order} this order already exists");
            return View();
            }
            return RedirectToAction(nameof(Index));

            //Slide existed = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            //return View(existed);
        }

        [HttpGet]
        public async Task<IActionResult> Update (int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }
            Slide existed = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            if (existed is null)
            {
                return NotFound();
            }
            return View(existed);
        }

        //public async Task<IActionResult> Delete(int? id, Slide slide)
        //{
        //    //if (id is null || id < 1)
        //    //{
        //    //    return BadRequest();
        //    //}
        //    //Slide existed = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
        //    //if (existed is null)
        //    //{
        //    //    return NotFound();
        //    //}
        //    if (ModelState.IsValid)
        //    {
        //        return View();
        //    }
        //    bool result = await _context.Slides.AnyAsync(s => s.Id == slide.Id);
        //    if (result)
        //    {
        //        ModelState.AddModelError(nameof(Slide.Order), $"{slide.Order} this order already exists");
        //        return View();
        //    }
        //}




    }


}


