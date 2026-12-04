using CodeFirst.Data;
using CodeFirst.Models;

namespace CodeFirst.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public bool Register(User user)
        {
            _context.Users.Add(user);

            return _context.SaveChanges() > 0;
        }

        public User? GetByEmail(string email)
        {
            return _context.Users
                .FirstOrDefault(u => u.Email == email);
        }
    }
}