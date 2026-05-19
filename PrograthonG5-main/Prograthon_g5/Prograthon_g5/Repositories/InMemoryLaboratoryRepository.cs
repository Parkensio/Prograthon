using Prograthon_g5.Models;

namespace Prograthon_g5.Repositories
{
    public class InMemoryLaboratoryRepository
    {
        private static readonly List<Laboratory> _labs = new();
        private static int _nextId = 1;

        public List<Laboratory> GetAll()
        {
            return _labs;
        }

        public void Add(Laboratory lab)
        {
            lab.Id = _nextId++;
            _labs.Add(lab);
        }
    }
}