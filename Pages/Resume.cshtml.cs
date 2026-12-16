using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using aspnetWebApp.Models;
using aspnetWebApp.Data;

namespace aspnetWebApp.Pages;

public class ResumeModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public ResumeModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Student Resume { get; set; } = new();
    public bool CanEdit { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(student => student.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        Resume = student;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        CanEdit = !string.IsNullOrEmpty(userId) && student.UserId == userId;

        return Page();
    }
}