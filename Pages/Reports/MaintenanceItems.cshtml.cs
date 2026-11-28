using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.Reports;

public class MaintenanceItemsModel : PageModel
{
    private readonly CarCRMContext _context;

    public MaintenanceItemsModel(CarCRMContext context)
    {
        _context = context;
    }

    public IList<MaintenanceItem> Items { get; private set; } = [];

    public DateTime GeneratedAtUtc { get; private set; }

    public async Task OnGetAsync()
    {
        Items = await _context.MaintenanceItems
            .OrderBy(m => m.Name)
            .ToListAsync();

        GeneratedAtUtc = DateTime.UtcNow;
    }
}
