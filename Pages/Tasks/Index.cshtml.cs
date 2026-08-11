using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TaskOrganizer.Data;
using TaskOrganizer.Models;

namespace TaskOrganizer.Pages.Tasks;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    // Cualquier tarea con fecha límite se reclasifica dinámicamente según lo cerca que esté su
    // vencimiento; la urgencia elegida al crearla actúa como piso (nunca baja, solo puede subir).
    private const double UrgentWindowDays = 3;
    private const double SuperUrgentWindowDays = 1;

    private enum UrgencyRank { ConFecha = 0, Urgente = 1, SuperUrgente = 2 }

    public IndexModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public List<TaskItem> SuperUrgentTasks { get; set; } = new();
    public List<TaskItem> UrgentTasks { get; set; } = new();
    public List<TaskItem> ScheduledTasks { get; set; } = new();
    public List<TaskItem> ExpiredTasks { get; set; } = new();
    public List<TaskItem> CompletedTasks { get; set; } = new();

    [BindProperty]
    public TaskItem NewTask { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);
        var tasks = await _context.Tasks
            .Where(t => t.UserId == userId)
            .ToListAsync();

        var now = DateTime.Now;

        foreach (var task in tasks)
        {
            if (task.IsCompleted)
            {
                CompletedTasks.Add(task);
                continue;
            }

            if (task.DueDate is DateTime due)
            {
                if (due < now)
                {
                    ExpiredTasks.Add(task);
                    continue;
                }

                var daysRemaining = (due - now).TotalDays;
                var timeRank = daysRemaining <= SuperUrgentWindowDays ? UrgencyRank.SuperUrgente
                    : daysRemaining <= UrgentWindowDays ? UrgencyRank.Urgente
                    : UrgencyRank.ConFecha;

                var manualRank = task.Urgency switch
                {
                    UrgencyLevel.SuperUrgente => UrgencyRank.SuperUrgente,
                    UrgencyLevel.Urgente => UrgencyRank.Urgente,
                    _ => UrgencyRank.ConFecha
                };

                var finalRank = timeRank > manualRank ? timeRank : manualRank;

                switch (finalRank)
                {
                    case UrgencyRank.SuperUrgente:
                        SuperUrgentTasks.Add(task);
                        break;
                    case UrgencyRank.Urgente:
                        UrgentTasks.Add(task);
                        break;
                    default:
                        ScheduledTasks.Add(task);
                        break;
                }
                continue;
            }

            switch (task.Urgency)
            {
                case UrgencyLevel.SuperUrgente:
                    SuperUrgentTasks.Add(task);
                    break;
                case UrgencyLevel.Urgente:
                    UrgentTasks.Add(task);
                    break;
                default:
                    ScheduledTasks.Add(task);
                    break;
            }
        }

        SuperUrgentTasks = SuperUrgentTasks.OrderBy(t => t.DueDate).ToList();
        UrgentTasks = UrgentTasks.OrderBy(t => t.DueDate).ToList();
        ScheduledTasks = ScheduledTasks.OrderBy(t => t.DueDate).ToList();
        ExpiredTasks = ExpiredTasks.OrderBy(t => t.DueDate).ToList();
        CompletedTasks = CompletedTasks.OrderByDescending(t => t.Id).ToList();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        var userId = _userManager.GetUserId(User);
        NewTask.UserId = userId!;
        _context.Tasks.Add(NewTask);
        await _context.SaveChangesAsync();
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleCompleteAsync(int id)
    {
        var userId = _userManager.GetUserId(User);
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task is not null)
        {
            task.IsCompleted = !task.IsCompleted;
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = _userManager.GetUserId(User);
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task is not null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRescheduleAsync(int id, DateTime newDueDate)
    {
        var userId = _userManager.GetUserId(User);
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (task is not null)
        {
            task.DueDate = newDueDate;
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
