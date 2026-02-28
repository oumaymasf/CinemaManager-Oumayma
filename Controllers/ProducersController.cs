using CinemaManager_Oumayma.Models.Cinema;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager_Oumayma.Controllers
{
    public class ProducersController : Controller
    {
        private readonly CinemaDbContext _context;

        public ProducersController(CinemaDbContext context)
        {
            _context = context;
        }

        // GET: ProducersController - Lister tous les producteurs
        public IActionResult Index()
        {
            var producers = _context.Producers.ToList();
            return View(producers);
        }

        // GET: ProducersController/Details/5 - Afficher les détails
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();

            var producer = _context.Producers.Find(id);
            if (producer == null) return NotFound();

            return View(producer);
        }

        // GET: ProducersController/Create - Afficher le formulaire de création
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProducersController/Create - Créer un nouveau producteur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producer producer)
        {
            if (ModelState.IsValid)
            {
                _context.Producers.Add(producer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(producer);
        }

        // GET: ProducersController/Edit/5 - Afficher le formulaire d'édition
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var producer = _context.Producers.Find(id);
            if (producer == null) return NotFound();

            return View(producer);
        }

        // POST: ProducersController/Edit/5 - Mettre à jour un producteur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Producer producer)
        {
            if (id != producer.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(producer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(producer);
        }

        // GET: ProducersController/Delete/5 - Afficher la confirmation de suppression
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var producer = _context.Producers.Find(id);
            if (producer == null) return NotFound();

            return View(producer);
        }

        // POST: ProducersController/Delete/5 - Supprimer définitivement
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var producer = _context.Producers.Find(id);
            if (producer != null)
            {
                _context.Producers.Remove(producer);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        // ✅ Étape 1 — Ajouter l’action ProdsAndTheirMovies
        public IActionResult ProdsAndTheirMovies()
        {
            var prods = _context.Producers
                                .Include(p => p.Movies)
                                .ToList();

            return View(prods);
        }
    }
}
