using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Prograthon_g5.Models;
using Prograthon_g5.Repositories;
using System.Linq;

namespace Prograthon_g5.Pages.Reservations
{
    public class IndexModel : PageModel
    {
        private readonly InMemoryReservationRepository _reservationRepo;
        private readonly InMemoryUserRepository _userRepo;
        private readonly InMemoryLaboratoryRepository _labRepo;

        public IndexModel(InMemoryReservationRepository reservationRepo,
            InMemoryUserRepository userRepo,
            InMemoryLaboratoryRepository labRepo)
        {
            _reservationRepo = reservationRepo;
            _userRepo = userRepo;
            _labRepo = labRepo;
        }

        public List<ReservationViewModel> Reservations { get; set; } = new();

        public void OnGet()
        {
            var users = _userRepo.GetAll();
            var labs = _labRepo.GetAll();
            Reservations = _reservationRepo.GetAll()
                .Where(r => r.Estado == "activa")
                .Select(r => new ReservationViewModel
                {
                    Id = r.Id,
                    UserName = users.FirstOrDefault(u => u.Id == r.UserId)?.Name ?? r.UserId.ToString(),
                    LabName = labs.FirstOrDefault(l => l.Id == r.LaboratoryId)?.Name ?? r.LaboratoryId.ToString(),
                    Fecha = r.Fecha,
                    HoraInicio = r.HoraInicio,
                    HoraFin = r.HoraFin,
                    Estado = r.Estado
                })
                .ToList();
        }

        public IActionResult OnPostCancel(int id)
        {
            _reservationRepo.Cancel(id);
            return RedirectToPage();
        }
    }
}
