using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Pages.Users
{
    public class DetailsModel : PageModel
    {
        private readonly IUserRepository _userRepository;

        public DetailsModel(IUserRepository userRepository)
        {
            _userRepository = userRepository;     
        }

        public new AbstractUser? User { get; private set; }

        public IActionResult OnGet(int id)
        {
            User = _userRepository.GetUser(id);

            // Проверка на null
            if (User == null)
            {
                return RedirectToPage("/NotFound");
            }
            return Page();
        }
    }
}
