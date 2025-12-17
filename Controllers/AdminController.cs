using ConstructionWebsite.Data;
using ConstructionWebsite.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ConstructionWebsite.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Login
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Admin/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Username == "admin" && model.Password == "admin123")
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, model.Username),
                        new Claim(ClaimTypes.Role, "Administrator"),
                    };

                    var claimsIdentity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    return RedirectToAction("Index", "Admin");
                }

                ViewBag.ErrorMessage = "Usuário ou senha inválidos.";
            }
            return View(model);
        }

        // GET: Admin/Logout
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Admin");
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            var contacts = await _context.Contacts.ToListAsync();
            return View(contacts);
        }

        // GET: Admin/Contacts
        public async Task<IActionResult> Contacts()
        {
            var contacts = await _context.Contacts.ToListAsync();
            return View(contacts);
        }

        // GET: Admin/Products
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        // GET: Admin/Services
        public async Task<IActionResult> Services()
        {
            var services = await _context.Services.ToListAsync();
            return View(services);
        }

        // GET: Admin/Gallery
        public async Task<IActionResult> Gallery()
        {
            var galleryItems = await _context.Gallery.Include(g => g.Service).ToListAsync();
            return View(galleryItems);
        }

        // CRUD para Produtos
        public IActionResult CreateProduct() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct([Bind("Name,Description,ImageURL")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Products));
            }
            return View(product);
        }

        public async Task<IActionResult> EditProduct(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(int id, [Bind("ProductID,Name,Description,ImageURL")] Product product)
        {
            if (id != product.ProductID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Products));
            }
            return View(product);
        }

        public async Task<IActionResult> DeleteProduct(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("DeleteProduct")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProductConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null) _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Products));
        }

        private bool ProductExists(int id) => _context.Products.Any(e => e.ProductID == id);

        // CRUD para Serviços
        public IActionResult CreateService() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateService([Bind("Name,Description")] Service service)
        {
            if (ModelState.IsValid)
            {
                _context.Add(service);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Services));
            }
            return View(service);
        }

        public async Task<IActionResult> EditService(int? id)
        {
            if (id == null) return NotFound();
            var service = await _context.Services.FindAsync(id);
            if (service == null) return NotFound();
            return View(service);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditService(int id, [Bind("ServiceID,Name,Description")] Service service)
        {
            if (id != service.ServiceID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(service);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ServiceExists(service.ServiceID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Services));
            }
            return View(service);
        }

        public async Task<IActionResult> DeleteService(int? id)
        {
            if (id == null) return NotFound();
            var service = await _context.Services.FirstOrDefaultAsync(m => m.ServiceID == id);
            if (service == null) return NotFound();
            return View(service);
        }

        [HttpPost, ActionName("DeleteService")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteServiceConfirmed(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null) _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Services));
        }

        private bool ServiceExists(int id) => _context.Services.Any(e => e.ServiceID == id);

        // CRUD para Galeria
        public IActionResult CreateGallery()
        {
            ViewBag.Services = new SelectList(_context.Services, "ServiceID", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGallery([Bind("ServiceID,BeforeImageURL,AfterImageURL,Description")] Gallery gallery)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gallery);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Gallery));
            }
            ViewBag.Services = new SelectList(_context.Services, "ServiceID", "Name", gallery.ServiceID);
            return View(gallery);
        }

        public async Task<IActionResult> EditGallery(int? id)
        {
            if (id == null) return NotFound();
            var gallery = await _context.Gallery.FindAsync(id);
            if (gallery == null) return NotFound();
            ViewBag.Services = new SelectList(_context.Services, "ServiceID", "Name", gallery.ServiceID);
            return View(gallery);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGallery(int id, [Bind("ImageID,ServiceID,BeforeImageURL,AfterImageURL,Description")] Gallery gallery)
        {
            if (id != gallery.ImageID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gallery);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GalleryExists(gallery.ImageID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Gallery));
            }
            ViewBag.Services = new SelectList(_context.Services, "ServiceID", "Name", gallery.ServiceID);
            return View(gallery);
        }

        public async Task<IActionResult> DeleteGallery(int? id)
        {
            if (id == null) return NotFound();
            var gallery = await _context.Gallery.FirstOrDefaultAsync(m => m.ImageID == id);
            if (gallery == null) return NotFound();
            return View(gallery);
        }

        [HttpPost, ActionName("DeleteGallery")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGalleryConfirmed(int id)
        {
            var gallery = await _context.Gallery.FindAsync(id);
            if (gallery != null) _context.Gallery.Remove(gallery);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Gallery));
        }

        private bool GalleryExists(int id) => _context.Gallery.Any(e => e.ImageID == id);
    }
}

