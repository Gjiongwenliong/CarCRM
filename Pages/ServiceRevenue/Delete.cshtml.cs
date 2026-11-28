using CarCRM.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarCRM.Pages.RevenueRecords;

public class DeleteModel(CarCRMContext context) : PageModel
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
        var revenue = await _context.ServiceRevenues.FindAsync(ServiceRevenue.Id);
        if (revenue == null)
        {
            return NotFound();
        }

        _context.ServiceRevenues.Remove(revenue);
        await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
