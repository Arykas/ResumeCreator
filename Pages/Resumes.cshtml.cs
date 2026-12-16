using aspnetWebApp.Models;
using aspnetWebApp.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace aspnetWebApp.Pages;

public class ResumesModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public ResumesModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Student> Students { get; set; } = new();
    public List<string> Specialities { get; set; } = new();
    public string Search { get; set; } = "";
    public string SpecialityFilter { get; set; } = "";
    public string SortBy { get; set; } = "id";
    public string SortDir { get; set; } = "desc";

    // Допустимые варианты — защита от подмены параметров в URL
    private static readonly string[] AllowedSortBy = { "id", "name", "speciality", "course" };

    public async Task OnGetAsync(
        string? search,
        string? specialityFilter,
        string? sortBy,
        string? sortDir)
    {
        var allStudents = await _context.Students
            .AsNoTracking()
            .ToListAsync();

        Search = search?.Trim() ?? "";
        SpecialityFilter = specialityFilter ?? "";

        // Нормализуем сортировку
        SortBy = AllowedSortBy.Contains(sortBy) ? sortBy! : "id";
        SortDir = sortDir == "asc" ? "asc" : "desc";

        // Список специальностей — по алфавиту
        Specialities = allStudents
            .Select(student => student.Speciality)
            .Where(speciality => !string.IsNullOrWhiteSpace(speciality))
            .Distinct()
            .OrderBy(speciality => speciality)
            .ToList();

        // Фильтрация
        var filteredStudents = allStudents.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            filteredStudents = filteredStudents
                .Where(student => student.Name.Contains(
                    Search,
                    StringComparison.OrdinalIgnoreCase
                ));
        }

        if (!string.IsNullOrWhiteSpace(SpecialityFilter))
        {
            filteredStudents = filteredStudents
                .Where(student => student.Speciality == SpecialityFilter);
        }

        // Сортировка
        var asc = SortDir == "asc";

        filteredStudents = SortBy switch
        {
            "name" => asc
                ? filteredStudents.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                : filteredStudents.OrderByDescending(s => s.Name, StringComparer.OrdinalIgnoreCase),

            "speciality" => asc
                ? filteredStudents.OrderBy(s => s.Speciality, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(s => s.Name)
                : filteredStudents.OrderByDescending(s => s.Speciality, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(s => s.Name),

            "course" => asc
                ? filteredStudents.OrderBy(s => s.Course)
                    .ThenBy(s => s.Name)
                : filteredStudents.OrderByDescending(s => s.Course)
                    .ThenBy(s => s.Name),

            _ => asc
                ? filteredStudents.OrderBy(s => s.Id)
                : filteredStudents.OrderByDescending(s => s.Id),
        };

        Students = filteredStudents.ToList();
    }
}