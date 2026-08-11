using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaskOrganizer.Data;
using TaskOrganizer.Models;

namespace TaskOrganizer.Pages.Tasks;

[Authorize]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public EditModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [BindProperty]
    public TaskItem Task { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = _userManager.GetUserId(User);
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task is null) return RedirectToPage("Index");

        Task = task;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = _userManager.GetUserId(User);
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == Task.Id && t.UserId == userId);
        if (task is null) return RedirectToPage("Index");

        task.Title = Task.Title;
        task.Description = Task.Description;
        task.Urgency = Task.Urgency;
        task.DueDate = Task.DueDate;
        task.Quantity = Task.Quantity;
        task.ReportTo = Task.ReportTo;
        task.RelatedEmails = Task.RelatedEmails;
        task.RelatedPhones = Task.RelatedPhones;

        await _context.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}