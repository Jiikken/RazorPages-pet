using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Models;
using WebApp.Models.Roles;
using WebApp.Services;

namespace WebApp.Pages.Users
{
    public class UsersModel : PageModel
    {
        private readonly IUserRepository _db;

        public UsersModel(IUserRepository db)
        {
            _db = db;
        }

        public IEnumerable<AbstractUser> Users { get; set; }



        public void OnGet()
        {
            Users = _db.GetAllUsers();
        }
    }
}
