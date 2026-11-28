using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.Reports;

public class ServiceRecordsModel : PageModel
{
    private readonly CarCRMContext _context;

    public ServiceRecordsModel(CarCRMContext context)
    {
        _context = context;
    }

    public IList<ServiceRecord> Items { get; private set; } = [];

    public DateTime GeneratedAtUtc { get; private set; }

    public async Task OnGetAsync()
    {
        Items = await _context.ServiceRecords
            .Include(s => s.Car)
            .ThenInclude(c => c.Customer)
            .Include(s => s.Customer)
            .Include(s => s.MaintenanceItem)
            .OrderByDescending(s => s.ServiceDate)
            .ToListAsync();

        GeneratedAtUtc = DateTime.UtcNow;
    }
}
