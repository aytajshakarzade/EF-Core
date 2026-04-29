using EF_Core.DAL.Contexts;
using EF_Core.Models;
using EF_Core.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EF_Core.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var homeVM = new HomeVM
            {
                Products = _context.Products.ToList(),
                Sliders = _context.Sliders.ToList()
            };

            return View(homeVM);
        }
        }
    }