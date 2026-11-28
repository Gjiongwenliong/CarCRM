using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.Reports;

public class CarsModel : PageModel
{
    private readonly CarCRMContext _context;

    public CarsModel(CarCRMContext context)
    {
        _context = context;
    }

    public IList<Car> Cars { get; private set; } = [];

    public DateTime GeneratedAtUtc { get; private set; }

    public async Task OnGetAsync()
    {
        Cars = await _context.Cars
            .Include(c => c.Customer)
            .OrderBy(c => c.Brand)
            .ThenBy(c => c.Model)
            .ThenBy(c => c.PlateNumber)
            .ToListAsync();

        GeneratedAtUtc = DateTime.UtcNow;
    }
}
