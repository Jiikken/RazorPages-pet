using WebApp.Models;

namespace WebApp.Services
{
    public interface IUserRepository
    {
        IEnumerable<AbstractUser> GetAllUsers();
        AbstractUser? GetUser(int id);
        AbstractUser? Update(AbstractUser updateUser);

    }
}
