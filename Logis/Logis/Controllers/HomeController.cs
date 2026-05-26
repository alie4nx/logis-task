using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Logis.Data;
using Logis.ViewModels;

namespace Logis.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["ActivePage"] = "Home";
            ViewData["BodyClass"] = "index-page";

            var vm = new HomeVM
            {
                Services = await _context.Services
                                         .OrderBy(s => s.Order)
                                         .ToListAsync()
            };

            return View(vm);
        }
    }
}