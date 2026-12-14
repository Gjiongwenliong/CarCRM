using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.CostYield;

public class IndexModel(CarCRMContext context) : PageModel
{
    public IList<CarCRM.Models.CostYield> CostYields { get; private set; } = [];

    public async Task OnGetAsync()
    {
        CostYields = await context.CostYields
            .AsNoTracking()
            .OrderByDescending(item => item.ServiceDate)
            .ThenByDescending(item => item.Id)
            .ToListAsync();
    }
}
