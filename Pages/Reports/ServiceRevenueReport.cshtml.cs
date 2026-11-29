using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.Reports;

public class ServiceRevenueReportModel : PageModel
{
    private readonly CarCRMContext _context;

    public ServiceRevenueReportModel(CarCRMContext context)
    {
        _context = context;
    }

    public IList<Models.ServiceRevenue> Items { get; private set; } = [];

    public DateTime GeneratedAtUtc { get; private set; }

    public decimal TotalRevenue { get; private set; }
    public decimal TotalPostedCost { get; private set; }
    public decimal TotalEstimatedProfit { get; private set; }
    public decimal TotalPartCost { get; private set; }
    public decimal TotalLaborCost { get; private set; }

    public async Task OnGetAsync()
    {
        Items = await _context.ServiceRevenues
            .OrderByDescending(s => s.ServiceDate)
            .ToListAsync();

        GeneratedAtUtc = DateTime.UtcNow;

        // Calculate totals
        TotalRevenue = Items.Sum(s => s.Revenue);
        TotalPostedCost = Items.Sum(s => s.PostedCost);
        TotalEstimatedProfit = Items.Sum(s => s.EstimatedProfit);
        TotalPartCost = Items.Sum(s => s.PartCost);
        TotalLaborCost = Items.Sum(s => s.LaborCost);
    }
}


