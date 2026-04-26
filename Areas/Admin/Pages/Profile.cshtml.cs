using System.Collections.Generic;
using System.Threading.Tasks;
using exam.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace exam.Areas.Admin.Pages
{
    [Authorize(Roles = "Admin")]
    public class ProfileModel : PageModel
    {
        private readonly UserManager<User> _userManager;

        public ProfileModel(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public User? CurrentUser { get; private set; }
        public IList<string> Roles { get; private set; } = new List<string>();

        public async Task OnGetAsync()
        {
            CurrentUser = await _userManager.GetUserAsync(User);
            if (CurrentUser != null)
            {
                Roles = await _userManager.GetRolesAsync(CurrentUser);
            }
        }
    }
}