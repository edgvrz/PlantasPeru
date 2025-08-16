using Microsoft.AspNetCore.Mvc;
using PlantasPeru.Data;  // Aquí está tu DbContext
using PlantasPeru.Models;

namespace PlantasPeru.Controllers
{
    public class PlantasController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inyectamos el DbContext en el constructor
        public PlantasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Plantas
        public IActionResult Index()
        {
            var plantas = _context.Plantas.ToList();
            return View(plantas);
        }

        // GET: /Plantas/Details/5
        public IActionResult Details(int id)
        {
            var planta = _context.Plantas.FirstOrDefault(p => p.Id == id);
            if (planta == null)
            {
                return NotFound();
            }
            return View(planta);
        }

        // GET: /Plantas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Plantas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Planta planta)
        {
            if (ModelState.IsValid)
            {
                _context.Plantas.Add(planta);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(planta);
        }

        // GET: /Plantas/Edit/5
        public IActionResult Edit(int id)
        {
            var planta = _context.Plantas.Find(id);
            if (planta == null)
            {
                return NotFound();
            }
            return View(planta);
        }

        // POST: /Plantas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Planta planta)
        {
            if (id != planta.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(planta);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(planta);
        }

        // GET: /Plantas/Delete/5
        public IActionResult Delete(int id)
        {
            var planta = _context.Plantas.Find(id);
            if (planta == null)
            {
                return NotFound();
            }
            return View(planta);
        }

        // POST: /Plantas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var planta = _context.Plantas.Find(id);
            if (planta != null)
            {
                _context.Plantas.Remove(planta);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
