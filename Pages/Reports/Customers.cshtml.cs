using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.Reports;

public class CustomersModel : PageModel
{
    private readonly CarCRMContext _context;

    public CustomersModel(CarCRMContext context)
    {
        _context = context;
    }

    public IList<Customer> Customers { get; private set; } = [];

    public DateTime GeneratedAtUtc { get; private set; }

    public async Task OnGetAsync()
    {
        Customers = await _context.Customers
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Email)
            .ToListAsync();

        GeneratedAtUtc = DateTime.UtcNow;
    }
}
