using Microsoft.AspNetCore.Mvc;
using Prograthon_g5.Models;
using Prograthon_g5.Repositories;

namespace Prograthon_g5.Controllers
{
    public class UsersController : Controller
    {
        private readonly InMemoryUserRepository _repo = new();

        // GET: /Users
        public IActionResult Index()
        {
            var users = _repo.GetAll();
            return View(users);
        }

        // GET: /Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            if (!ModelState.IsValid)
                return View(user);

            // Normalizamos el tipo (opcional)
            user.Type = user.Type?.Trim();

            _repo.Add(user);
            return RedirectToAction(nameof(Index));
        }
    }
}