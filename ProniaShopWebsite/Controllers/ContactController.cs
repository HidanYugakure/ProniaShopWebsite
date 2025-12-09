using Microsoft.AspNetCore.Mvc;

namespace ProniaShopWebsite.Controllers
{
    public class ContactController: Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
