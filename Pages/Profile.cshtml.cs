using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using aspnetWebApp.Data;
using aspnetWebApp.Models;

namespace aspnetWebApp.Pages;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;
    public ProfileModel(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }
    public ApplicationUser Account { get; set; } = default!;
    public int ResumeCount { get; set; }
    [BindProperty]
    public ProfileInput Input { get; set; } = new();
    public class ProfileInput
    {
        [Required(ErrorMessage = "Введите имя")]
        [StringLength(50, ErrorMessage = "Максимум 50 символов")]
        public string DisplayName { get; set; } = "";
        [Phone(ErrorMessage = "Введите корректный номер телефона")]
        public string? PhoneNumber { get; set; }
    }
    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();
        Account = user;
        Input.DisplayName = user.DisplayName;
        Input.PhoneNumber = user.PhoneNumber;
        ResumeCount = await _context.Students
            .CountAsync(student => student.UserId == user.Id);
        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();
        Account = user;
        ResumeCount = await _context.Students
            .CountAsync(student => student.UserId == user.Id);
        if (!ModelState.IsValid)
            return Page();
        user.DisplayName = Input.DisplayName.Trim();
        user.PhoneNumber = Input.PhoneNumber?.Trim();
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }
        TempData["ProfileSuccess"] = "Профиль успешно обновлен";
        return RedirectToPage();
    }
}
