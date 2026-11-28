using CarCRM.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.Reports;

public class RemindersModel : PageModel
{
    private readonly CarCRMContext _context;

    public RemindersModel(CarCRMContext context)
    {
        _context = context;
    }

    public IList<CarCRM.Models.Reminder> Items { get; private set; } = [];

    public DateTime GeneratedAtUtc { get; private set; }

    public async Task OnGetAsync()
    {
        Items = await _context.Reminders
            .Include(r => r.Car)
            .ThenInclude(c => c!.Customer)
            .OrderBy(r => r.ReminderDate)
            .ToListAsync();

        GeneratedAtUtc = DateTime.UtcNow;
    }
}
