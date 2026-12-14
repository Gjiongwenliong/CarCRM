using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.ServiceRecords;

public class DeleteModel(CarCRMContext context) : PageModel
{
    private readonly CarCRMContext _context = context;

    [BindProperty]
    public ServiceRecord ServiceRecord { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var serviceRecord = await _context.ServiceRecords
            .Include(s => s.Car)
            .ThenInclude(c => c.Customer)
            .Include(s => s.Customer)
            .Include(s => s.MaintenanceItem)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (serviceRecord == null)
        {
            return NotFound();
        }

        ServiceRecord = serviceRecord;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var serviceRecord = await _context.ServiceRecords
            .FirstOrDefaultAsync(record => record.Id == ServiceRecord.Id);
        if (serviceRecord == null)
        {
            return NotFound();
        }

        var maintenanceItem = await _context.MaintenanceItems
            .FirstOrDefaultAsync(item => item.Id == serviceRecord.MaintenanceItemId);

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var revenue = await _context.ServiceRevenues
            .FirstOrDefaultAsync(r => r.ServiceRecordId == serviceRecord.Id);
        if (revenue != null)
        {
            _context.ServiceRevenues.Remove(revenue);
        }

        var costYield = await _context.CostYields
            .FirstOrDefaultAsync(c => c.ServiceRecordId == serviceRecord.Id);
        if (costYield != null)
        {
            _context.CostYields.Remove(costYield);
        }

        if (maintenanceItem != null)
        {
            maintenanceItem.Stock += 1;
        }

        _context.ServiceRecords.Remove(serviceRecord);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return RedirectToPage("./Index");
    }
}
