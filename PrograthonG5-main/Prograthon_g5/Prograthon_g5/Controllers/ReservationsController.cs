using Microsoft.AspNetCore.Mvc;
using Prograthon_g5.Models;
using Prograthon_g5.Repositories;

namespace Prograthon_g5.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly InMemoryReservationRepository _reservationRepo;
        private readonly InMemoryUserRepository _userRepo;
        private readonly InMemoryLaboratoryRepository _labRepo;

        public ReservationsController(InMemoryReservationRepository reservationRepo,
            InMemoryUserRepository userRepo,
            InMemoryLaboratoryRepository labRepo)
        {
            _reservationRepo = reservationRepo;
            _userRepo = userRepo;
            _labRepo = labRepo;
        }

        public IActionResult Index()
        {
            var reservations = _reservationRepo.GetAll();
            // build view models joining user and lab names
            var models = reservations.Select(r => new Prograthon_g5.Models.ReservationViewModel
            {
                Id = r.Id,
                UserName = _userRepo.GetAll().FirstOrDefault(u => u.Id == r.UserId)?.Name ?? r.UserId.ToString(),
                LabName = _labRepo.GetAll().FirstOrDefault(l => l.Id == r.LaboratoryId)?.Name ?? r.LaboratoryId.ToString(),
                Fecha = r.Fecha,
                HoraInicio = r.HoraInicio,
                HoraFin = r.HoraFin,
                Estado = r.Estado
            }).ToList();

            return View(models);
        }

        public IActionResult List()
        {
            var list = _reservationRepo.GetAll();
            return Json(list);
        }

        public IActionResult Create()
        {
            ViewBag.Users = _userRepo.GetAll();
            ViewBag.Labs = _labRepo.GetAll();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Reservation dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Users = _userRepo.GetAll();
                ViewBag.Labs = _labRepo.GetAll();
                return View(dto);
            }

            _reservationRepo.Add(dto);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Cancel(int id)
        {
            _reservationRepo.Cancel(id);
            return RedirectToAction("Index");
        }

        public class CancelRequest { public int id { get; set; } }
    }
}
