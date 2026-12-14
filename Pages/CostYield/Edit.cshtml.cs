using CarCRM.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.CostYield;

public class EditModel(CarCRMContext context) : PageModel
{
    [BindProperty]
    public CarCRM.Models.CostYield CostYield { get; set; } = default!;

    public SelectList ServiceRecordList { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await context.CostYields.FindAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        CostYield = item;
        await LoadServiceRecordsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadServiceRecordsAsync();
            return Page();
        }

        var serviceRecord = await context.ServiceRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(record => record.Id == CostYield.ServiceRecordId);

        if (serviceRecord == null)
        {
            ModelState.AddModelError("CostYield.ServiceRecordId", "Select a valid service record.");
            await LoadServiceRecordsAsync();
            return Page();
        }

        if (await context.CostYields.AnyAsync(item =>
                item.ServiceRecordId == CostYield.ServiceRecordId &&
                item.Id != CostYield.Id))
        {
            ModelState.AddModelError("CostYield.ServiceRecordId", "A cost/yield record already exists for this service record.");
            await LoadServiceRecordsAsync();
            return Page();
        }

        CostYield.ServiceDate = serviceRecord.ServiceDate;
        context.Attach(CostYield).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await context.CostYields.AnyAsync(item => item.Id == CostYield.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToPage("./Index");
    }

    private async Task LoadServiceRecordsAsync()
    {
        ServiceRecordList = new SelectList(
            await context.ServiceRecords
                .AsNoTracking()
                .OrderByDescending(record => record.ServiceDate)
                .Select(record => new
                {
                    record.Id,
                    Display = $"#{record.Id} - {record.ServiceDate:yyyy-MM-dd}"
                })
                .ToListAsync(),
            "Id",
            "Display",
            CostYield.ServiceRecordId
        );
    }
}
