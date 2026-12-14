using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.ServiceRecords;

public class EditModel(CarCRMContext context) : PageModel
{
    private readonly CarCRMContext _context = context;

    [BindProperty]
    public ServiceRecord ServiceRecord { get; set; } = default!;

    public SelectList CarList { get; set; } = default!;
    public SelectList MaintenanceItemList { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var serviceRecord = await _context.ServiceRecords.FindAsync(id);
        if (serviceRecord == null)
        {
            return NotFound();
        }

        ServiceRecord = serviceRecord;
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

        var currentRecord = await _context.ServiceRecords
            .FirstOrDefaultAsync(r => r.Id == ServiceRecord.Id);
        if (currentRecord == null)
        {
            return NotFound();
        }

        var previousMaintenanceItem = await _context.MaintenanceItems
            .FirstOrDefaultAsync(m => m.Id == currentRecord.MaintenanceItemId);
        var selectedMaintenanceItem = await _context.MaintenanceItems
            .FirstOrDefaultAsync(m => m.Id == ServiceRecord.MaintenanceItemId);

        if (selectedMaintenanceItem == null || previousMaintenanceItem == null)
        {
            ModelState.AddModelError("ServiceRecord.MaintenanceItemId", "Please select a valid maintenance item.");
            await LoadSelectListsAsync();
            return Page();
        }

        var changedMaintenanceItem = currentRecord.MaintenanceItemId != ServiceRecord.MaintenanceItemId;
        if (changedMaintenanceItem && selectedMaintenanceItem.Stock <= 0)
        {
            ModelState.AddModelError("ServiceRecord.MaintenanceItemId", "Selected maintenance item is out of stock. Please purchase parts first.");
            await LoadSelectListsAsync();
            return Page();
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();

        if (changedMaintenanceItem)
        {
            previousMaintenanceItem.Stock += 1;
            selectedMaintenanceItem.Stock -= 1;
        }

        currentRecord.CarId = ServiceRecord.CarId;
        currentRecord.IdCustomer = selectedCar.IdCustomer;
        currentRecord.MaintenanceItemId = ServiceRecord.MaintenanceItemId;
        currentRecord.ServiceDate = ServiceRecord.ServiceDate;
        currentRecord.Mileage = ServiceRecord.Mileage;
        currentRecord.Cost = ServiceRecord.Cost;
        currentRecord.Remarks = ServiceRecord.Remarks;
        await _context.SaveChangesAsync();

        var updatedRecord = await _context.ServiceRecords
            .AsNoTracking()
            .Include(s => s.Car)
            .ThenInclude(c => c.Customer)
            .Include(s => s.Customer)
            .Include(s => s.MaintenanceItem)
            .FirstOrDefaultAsync(s => s.Id == currentRecord.Id);

        if (updatedRecord == null)
        {
            return NotFound();
        }

        var revenue = await _context.ServiceRevenues
            .FirstOrDefaultAsync(r => r.ServiceRecordId == updatedRecord.Id);

        if (revenue == null)
        {
            revenue = new CarCRM.Models.ServiceRevenue
            {
                ServiceRecordId = updatedRecord.Id,
                Revenue = updatedRecord.Cost
            };
            _context.ServiceRevenues.Add(revenue);
        }

        ServiceRevenueMapping.ApplyFromServiceRecord(revenue, updatedRecord);

        var costYield = await _context.CostYields
            .FirstOrDefaultAsync(c => c.ServiceRecordId == updatedRecord.Id);
        if (costYield == null)
        {
            costYield = new CarCRM.Models.CostYield
            {
                ServiceRecordId = updatedRecord.Id
            };
            _context.CostYields.Add(costYield);
        }

        costYield.Cost = updatedRecord.MaintenanceItem.RawCost;
        costYield.Yield = updatedRecord.Cost;
        costYield.ServiceDate = updatedRecord.ServiceDate;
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
            "Display",
            ServiceRecord.CarId
        );

        MaintenanceItemList = new SelectList(
            await _context.MaintenanceItems
                .Select(m => new
                {
                    m.Id,
                    Display = m.Name
                })
                .ToListAsync(),
            "Id",
            "Display",
            ServiceRecord.MaintenanceItemId
        );
    }
}
