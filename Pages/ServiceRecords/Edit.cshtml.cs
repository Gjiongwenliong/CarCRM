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

        var hasMaintenanceItem = await _context.MaintenanceItems
            .AsNoTracking()
            .AnyAsync(m => m.Id == ServiceRecord.MaintenanceItemId);

        if (!hasMaintenanceItem)
        {
            ModelState.AddModelError("ServiceRecord.MaintenanceItemId", "Please select a valid maintenance item.");
            await LoadSelectListsAsync();
            return Page();
        }

        ServiceRecord.IdCustomer = selectedCar.IdCustomer;
        _context.Attach(ServiceRecord).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var exists = await _context.ServiceRecords.AnyAsync(e => e.Id == ServiceRecord.Id);
            if (!exists)
            {
                return NotFound();
            }

            throw;
        }

        var updatedRecord = await _context.ServiceRecords
            .AsNoTracking()
            .Include(s => s.Car)
            .ThenInclude(c => c.Customer)
            .Include(s => s.Customer)
            .Include(s => s.MaintenanceItem)
            .FirstOrDefaultAsync(s => s.Id == ServiceRecord.Id);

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
        await _context.SaveChangesAsync();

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
