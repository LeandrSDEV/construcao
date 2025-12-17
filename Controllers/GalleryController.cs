using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConstructionWebsite.Data;

namespace ConstructionWebsite.Controllers
{
    public class GalleryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GalleryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Gallery
        public async Task<IActionResult> Index()
        {
            var gallery = await _context.Gallery.Include(g => g.Service).ToListAsync();
            return View(gallery);
        }
    }
}
