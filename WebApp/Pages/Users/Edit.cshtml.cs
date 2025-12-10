using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Pages.Users
{
    public class EditModel : PageModel
    {
        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public EditModel(IUserRepository userRepository, IWebHostEnvironment webHostEnvironment)
        {
            _userRepository = userRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public new AbstractUser? User { get; set; }

        [BindProperty]
        public IFormFile? Photo { get; set; }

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

        public IActionResult OnPost(AbstractUser user)
        {
            if (Photo != null)
            {
                if (user.PhotoPath != null)
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", user.PhotoPath);
                    System.IO.File.Delete(filePath);
                }

                user.PhotoPath = ProcessUploadedFile();
            }

            User = _userRepository.Update(user);
            return RedirectToPage("Users");
        }
        
        private string ProcessUploadedFile()
        {
            string? uniqueFileName = null;

            if (Photo != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + Photo.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fs = new FileStream(filePath, FileMode.Create))
                {
                    Photo.CopyTo(fs);
                }
            }

            return uniqueFileName;
        }
    }
}
