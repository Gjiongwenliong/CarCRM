using CarCRM.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.CostYield;

public class DetailsModel(CarCRMContext context) : PageModel
{
    public CarCRM.Models.CostYield CostYield { get; private set; } = default!;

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
}
