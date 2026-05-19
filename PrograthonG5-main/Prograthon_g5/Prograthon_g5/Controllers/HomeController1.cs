using Microsoft.AspNetCore.Mvc;
using Prograthon_g5.Models;
using Prograthon_g5.Repositories;

namespace Prograthon_g5.Controllers
{
    public class LaboratoriesController : Controller
    {
        private readonly InMemoryLaboratoryRepository _repo = new();

        // GET: /Laboratories
        public IActionResult Index()
        {
            var labs = _repo.GetAll();
            return View(labs);
        }

        // GET: /Laboratories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Laboratories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Laboratory lab)
        {
            if (!ModelState.IsValid)
                return View(lab);

            _repo.Add(lab);
            return RedirectToAction(nameof(Index));
        }
    }
}