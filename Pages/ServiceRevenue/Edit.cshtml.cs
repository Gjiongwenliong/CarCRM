using CarCRM.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.RevenueRecords;

public class EditModel(CarCRMContext context) : PageModel
{
    private readonly CarCRMContext _context = context;

    [BindProperty]
    public CarCRM.Models.ServiceRevenue ServiceRevenue { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var revenue = await _context.ServiceRevenues.FindAsync(id);
        if (revenue == null)
        {
            return NotFound();
        }

        ServiceRevenue = revenue;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var revenue = await _context.ServiceRevenues.FindAsync(ServiceRevenue.Id);
        if (revenue == null)
        {
            return NotFound();
        }

        var serviceRecord = await _context.ServiceRecords
            .AsNoTracking()
            .Include(s => s.MaintenanceItem)
            .FirstOrDefaultAsync(s => s.Id == revenue.ServiceRecordId);

        if (serviceRecord == null)
        {
            return NotFound();
        }

        revenue.ServiceDate = serviceRecord.ServiceDate;
        revenue.PostedCost = serviceRecord.Cost;
        revenue.EstimatedExpense = serviceRecord.MaintenanceItem.RawCost +
                                   serviceRecord.MaintenanceItem.HumanCost;
        revenue.Revenue = ServiceRevenue.Revenue;
        revenue.EstimatedProfit = revenue.Revenue - revenue.PostedCost;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.ServiceRevenues.AnyAsync(r => r.Id == revenue.Id))
            {
                return NotFound();
            }
            throw;
        }

        return RedirectToPage("./Index");
    }
}
