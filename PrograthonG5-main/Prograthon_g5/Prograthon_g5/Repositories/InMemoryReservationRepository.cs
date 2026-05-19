using Prograthon_g5.Models;

namespace Prograthon_g5.Repositories
{
    public class InMemoryReservationRepository
    {
        private static readonly List<Reservation> _reservations = new();
        private static int _nextId = 1;

        public List<Reservation> GetAll()
        {
            return _reservations;
        }

        public void Add(Reservation reservation)
        {
            reservation.Id = _nextId++;
            reservation.Estado ??= "activa";
            _reservations.Add(reservation);
        }

        public bool Cancel(int id)
        {
            var r = _reservations.FirstOrDefault(x => x.Id == id);
            if (r == null) return false;
            r.Estado = "cancelada";
            return true;
        }
    }
}
