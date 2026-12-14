using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarCRM.Data;
using CarCRM.Models;

public class CreateModel(CarCRMContext context) : PageModel
{
    private readonly CarCRMContext _context = context;

    [BindProperty]
    public ServiceRecord ServiceRecord { get; set; } = new();

    public SelectList CarList { get; set; } = default!;
    public SelectList MaintenanceItemList { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync()
    {
        ServiceRecord.ServiceDate = DateTime.Today;
        await LoadSelectListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync();
            return Page();
        }

        var selectedCar = await _context.Cars
            .AsNoTracking()
            .Include(c => c.Customer)
            .FirstOrDefaultAsync(c => c.Id == ServiceRecord.CarId);

        if (selectedCar == null)
        {
            ModelState.AddModelError("ServiceRecord.CarId", "Please select a valid car.");
            await LoadSelectListsAsync();
            return Page();
        }

        var maintenanceItem = await _context.MaintenanceItems
            .FirstOrDefaultAsync(m => m.Id == ServiceRecord.MaintenanceItemId);

        if (maintenanceItem == null)
        {
            ModelState.AddModelError("ServiceRecord.MaintenanceItemId", "Please select a valid maintenance item.");
            await LoadSelectListsAsync();
            return Page();
        }

        if (maintenanceItem.Stock <= 0)
        {
            ModelState.AddModelError("ServiceRecord.MaintenanceItemId", "Selected maintenance item is out of stock. Please purchase parts first.");
            await LoadSelectListsAsync();
            return Page();
        }

        ServiceRecord.IdCustomer = selectedCar.IdCustomer;

        await using var transaction = await _context.Database.BeginTransactionAsync();

        maintenanceItem.Stock -= 1;
        _context.ServiceRecords.Add(ServiceRecord);
        await _context.SaveChangesAsync();

        var createdRecord = await _context.ServiceRecords
            .AsNoTracking()
            .Include(s => s.Car)
            .ThenInclude(c => c.Customer)
            .Include(s => s.Customer)
            .Include(s => s.MaintenanceItem)
            .FirstOrDefaultAsync(s => s.Id == ServiceRecord.Id);

        if (createdRecord == null)
        {
            return NotFound();
        }

        var revenue = new CarCRM.Models.ServiceRevenue
        {
            ServiceRecordId = createdRecord.Id,
            Revenue = createdRecord.Cost
        };
        ServiceRevenueMapping.ApplyFromServiceRecord(revenue, createdRecord);
        _context.ServiceRevenues.Add(revenue);
        _context.CostYields.Add(new CostYield
        {
            ServiceRecordId = createdRecord.Id,
            ServiceDate = createdRecord.ServiceDate,
            Cost = createdRecord.MaintenanceItem.RawCost,
            Yield = createdRecord.Cost
        });
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return RedirectToPage("./Index");
    }

    private async Task LoadSelectListsAsync()
    {
        var cars = await _context.Cars
            .Include(c => c.Customer)
            .ToListAsync();
        CarList = new SelectList(
            cars.Select(c => new
            {
                c.Id,
                Display = c.Customer == null
                    ? c.DisplayName
                    : $"{c.DisplayName} - {c.Customer.Name}"
            }),
            "Id",
            "Display"
        );

        MaintenanceItemList = new SelectList(
            await _context.MaintenanceItems
                .Select(m => new {
                    m.Id,
                    Display = $"{m.Name} (Stock: {m.Stock} pcs)"
                })
                .ToListAsync(),
            "Id",
            "Display"
        );
    }
}
