using CodeFirst.Models;

namespace CodeFirst.Repositories
{
    public interface IUserRepository
    {
        bool Register(User user);

        User? GetByEmail(string email);
    }
}