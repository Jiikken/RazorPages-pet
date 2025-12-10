using WebApp.Models;
using WebApp.Models.Roles;

namespace WebApp.Services
{
    public class MockUserRepository : IUserRepository
    {
        private readonly List<AbstractUser> _usersList;

        public MockUserRepository()
        {
            _usersList = new List<AbstractUser>()
            {
                new Director(1, "Krytoi_Director", "Maria", "Ivanova", "slojniyParol", "Director@school.com")
                {
                    PhotoPath = "avatar.png"
                },
                new Teacher(2, "Ychitel", "Anton", "Afanasiev", "niktoNeDogadaeca", "teacherMath@inTheSchool.com")
                {
                    PhotoPath = "avatar3.png"
                },
                new Student(3, "Lebedy Gaga", "Ledy", "Gaga", "neLyblyYchica", "Student@school.com")
                {
                    PhotoPath = "avatar5.png"
                },
                new User(4, "Lalala", "No", "Body", "qwerty", "User@example.com")
            };
        }

        public IEnumerable<AbstractUser> GetAllUsers()
        {
            return _usersList;
        }

        public AbstractUser? GetUser(int id)
        {
            return _usersList.FirstOrDefault(x => x.GetId() == id);
        }

        public AbstractUser? Update(AbstractUser updateUser)
        {
            AbstractUser? user = _usersList.FirstOrDefault(x => x.GetId() == updateUser.GetId());
            
            if (user != null)
            {
                user.EditFirstName(updateUser.GetFirstName());
                user.EditEmail(updateUser.GetEmail());
                user.Role = updateUser.Role;
                user.PhotoPath = updateUser.PhotoPath;
            }
            return user;
        }
    }
}
