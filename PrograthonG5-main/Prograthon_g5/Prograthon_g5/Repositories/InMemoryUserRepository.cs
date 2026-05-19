using Prograthon_g5.Models;

namespace Prograthon_g5.Repositories
{
    public class InMemoryUserRepository
    {
        private static readonly List<User> _users = new();
        private static int _nextId = 1;

        public List<User> GetAll()
        {
            return _users;
        }

        public void Add(User user)
        {
            user.Id = _nextId++;
            _users.Add(user);
        }
    }
}