using CarCRM.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.CostYield;

public class DeleteModel(CarCRMContext context) : PageModel
{
    [BindProperty]
    public CarCRM.Models.CostYield CostYield { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await context.CostYields
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        CostYield = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var item = await context.CostYields.FindAsync(CostYield.Id);
        if (item == null)
        {
            return NotFound();
        }

        context.CostYields.Remove(item);
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
