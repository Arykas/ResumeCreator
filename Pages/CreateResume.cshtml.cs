using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using aspnetWebApp.Models;
using aspnetWebApp.Data;

namespace aspnetWebApp.Pages;

[Authorize]
public class CreateResumeModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateResumeModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public required string Name { get; set; }

    [BindProperty]
    public required string Phone { get; set; }

    [BindProperty]
    public required string Email { get; set; }

    [BindProperty]
    public required string Speciality { get; set; }

    [BindProperty]
    public required string Course { get; set; }

    [BindProperty]
    public required string BirthDate { get; set; }

    [BindProperty]
    public string[] Technologies { get; set; } = Array.Empty<string>();

    // НОВОЕ: поле "О себе"
    [BindProperty]
    public string? About { get; set; }

    public required string Message { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var student = new Student
        {
            Name = Name,
            Phone = Phone,
            Email = Email,
            Speciality = Speciality,
            Course = Course,
            BirthDate = BirthDate,
            Technologies = Technologies,
            About = About?.Trim() ?? "",   // НОВОЕ
            UserId = userId!
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return new JsonResult(student);
    }

    public async Task<IActionResult> OnGetStudentsAsync()
    {
        var students = await _context.Students
            .AsNoTracking()
            .ToListAsync();

        return new JsonResult(students);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var student = await _context.Students
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (student == null)
        {
            return new JsonResult(new
            {
                success = false,
                message = "Студент не найден или нет прав на удаление"
            });
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return new JsonResult(new
        {
            success = true
        });
    }
}