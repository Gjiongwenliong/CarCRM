using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.RevenueRecords;

public class IndexModel(CarCRMContext context) : PageModel
{
    private readonly CarCRMContext _context = context;

    public IList<CarCRM.Models.ServiceRevenue> Items { get; private set; } = [];
    public decimal TotalPostedCost { get; private set; }
    public decimal TotalRevenue { get; private set; }
    public decimal TotalPartCost { get; private set; }
    public decimal TotalLaborCost { get; private set; }
    public decimal TotalEstimatedExpense { get; private set; }
    public decimal TotalEstimatedProfit { get; private set; }
    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        await GenerateMissingAsync();
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostGenerateAsync()
    {
        var created = await GenerateMissingAsync();
        StatusMessage = created == 0
            ? "All revenue records are already generated."
            : $"{created} revenue record(s) generated.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSyncAsync()
    {
        var records = await LoadServiceRecordsAsync();
        var existing = await _context.ServiceRevenues.ToListAsync();
        var existingByRecord = existing.ToDictionary(r => r.ServiceRecordId);
        var created = 0;

        foreach (var record in records)
        {
            var revenue = existingByRecord.TryGetValue(record.Id, out var found)
                ? found
                : new CarCRM.Models.ServiceRevenue
                {
                    ServiceRecordId = record.Id,
                    Revenue = record.Cost
                };

            ServiceRevenueMapping.ApplyFromServiceRecord(revenue, record);

            if (revenue.Id == 0)
            {
                _context.ServiceRevenues.Add(revenue);
                created++;
            }
        }

        await _context.SaveChangesAsync();
        StatusMessage = $"Revenue records synchronized ({created} created).";
        return RedirectToPage();
    }

    private async Task<int> GenerateMissingAsync()
    {
        var records = await LoadServiceRecordsAsync();
        var existingIds = (await _context.ServiceRevenues
            .Select(r => r.ServiceRecordId)
            .ToListAsync())
            .ToHashSet();

        var revenueToAdd = records
            .Where(record => !existingIds.Contains(record.Id))
            .Select(record =>
            {
                var revenue = new CarCRM.Models.ServiceRevenue
                {
                    ServiceRecordId = record.Id,
                    Revenue = record.Cost
                };
                ServiceRevenueMapping.ApplyFromServiceRecord(revenue, record);
                return revenue;
            })
            .ToList();

        if (revenueToAdd.Count == 0)
        {
            return 0;
        }

        _context.ServiceRevenues.AddRange(revenueToAdd);
        await _context.SaveChangesAsync();
        return revenueToAdd.Count;
    }

    private async Task<List<ServiceRecord>> LoadServiceRecordsAsync()
    {
        return await _context.ServiceRecords
            .AsNoTracking()
            .Include(s => s.Car)
            .ThenInclude(c => c.Customer)
            .Include(s => s.Customer)
            .Include(s => s.MaintenanceItem)
            .ToListAsync();
    }

    private async Task LoadAsync()
    {
        Items = await _context.ServiceRevenues
            .AsNoTracking()
            .OrderByDescending(r => r.ServiceDate)
            .ToListAsync();

        TotalPostedCost = Items.Sum(i => i.PostedCost);
        TotalRevenue = Items.Sum(i => i.Revenue);
        TotalPartCost = Items.Sum(i => i.PartCost);
        TotalLaborCost = Items.Sum(i => i.LaborCost);
        TotalEstimatedExpense = Items.Sum(i => i.EstimatedExpense);
        TotalEstimatedProfit = Items.Sum(i => i.EstimatedProfit);
    }
}
