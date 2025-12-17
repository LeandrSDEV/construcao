using Microsoft.AspNetCore.Mvc;
using ConstructionWebsite.Data;
using ConstructionWebsite.Models;

namespace ConstructionWebsite.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Contact
        public IActionResult Index()
        {
            return View();
        }

        // POST: Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index([Bind("Name,Email,Phone,Message")] Contact contact)
        {
            if (ModelState.IsValid)
            {
                contact.ContactDate = DateTime.Now;
                _context.Add(contact);
                await _context.SaveChangesAsync();
                
                ViewBag.Message = "Sua mensagem foi enviada com sucesso! Entraremos em contato em breve.";
                ModelState.Clear();
                return View(new Contact());
            }
            return View(contact);
        }
    }
}
