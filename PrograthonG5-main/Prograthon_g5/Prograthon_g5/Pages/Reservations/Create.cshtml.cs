using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Prograthon_g5.Models;
using Prograthon_g5.Repositories;

namespace Prograthon_g5.Pages.Reservations
{
    public class CreateModel : PageModel
    {
        private readonly InMemoryReservationRepository _reservationRepo;
        private readonly InMemoryUserRepository _userRepo;
        private readonly InMemoryLaboratoryRepository _labRepo;

        public CreateModel(InMemoryReservationRepository reservationRepo,
            InMemoryUserRepository userRepo,
            InMemoryLaboratoryRepository labRepo)
        {
            _reservationRepo = reservationRepo;
            _userRepo = userRepo;
            _labRepo = labRepo;
        }

        public List<User> Users { get; set; } = new();
        public List<Laboratory> Laboratories { get; set; } = new();

        [BindProperty]
        public Reservation Reservation { get; set; }

        public void OnGet()
        {
            Users = _userRepo.GetAll();
            Laboratories = _labRepo.GetAll();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Users = _userRepo.GetAll();
                Laboratories = _labRepo.GetAll();
                return Page();
            }

            _reservationRepo.Add(Reservation);
            return RedirectToPage("Index");
        }
    }
}
