using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simuloation.DAL;
using Simuloation.Models;

namespace Simuloation.Controllers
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
            List<Product> product = await _context.Products
                .Include(p=>p.Category)
                .ToListAsync();
            return View(product);
        }
        public async Task<IActionResult> Details(int id)
        {
            Product product = await _context.Products
                .Include(p=>p.Category)
                .FirstOrDefaultAsync(product=>product.Id == id);
            return View(product);
        }
    }
}
