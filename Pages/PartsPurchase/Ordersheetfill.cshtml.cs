using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.PartsPurchase;

public class OrdersheetfillModel : PageModel
{
	private readonly CarCRMContext _context;

	public OrdersheetfillModel(CarCRMContext context)
	{
		_context = context;
	}

	public IList<MaintenanceItem> MaintenanceItems { get; private set; } = [];

	[TempData]
	public string? StatusMessage { get; set; }

	public async Task OnGetAsync()
	{
		await LoadItemsAsync();
	}

	public async Task<IActionResult> OnPostFulfillAsync(int maintenanceItemId, int requirementAmount, string? orderNumber)
	{
		if (requirementAmount < 0)
		{
			ModelState.AddModelError(string.Empty, "Requirement amount must be zero or greater.");
			await LoadItemsAsync();
			return Page();
		}

		var item = await _context.MaintenanceItems.FirstOrDefaultAsync(m => m.Id == maintenanceItemId);
		if (item == null)
		{
			return NotFound();
		}

		var currentStock = item.Stock;
		var purchaseQuantity = Math.Max(0, requirementAmount - currentStock);
		var normalizedOrderNumber = NormalizeOrderNumber(orderNumber);

		if (purchaseQuantity > 0)
		{
			var purchase = new CarCRM.Models.PartsPurchase
			{
				OrderNumber = normalizedOrderNumber,
				MaintenanceItemId = item.Id,
				Quantity = purchaseQuantity,
				PurchasedAtUtc = DateTime.UtcNow,
				Note = $"Auto-purchase generated to fulfill requirement amount {requirementAmount}."
			};

			purchase.ApplyToStock(item);
			_context.PartsPurchases.Add(purchase);
			await _context.SaveChangesAsync();

			StatusMessage = $"Order {normalizedOrderNumber} processed for '{item.Name}'. Purchased {purchaseQuantity} unit(s). Stock: {currentStock} -> {item.Stock}.";
		}
		else
		{
			StatusMessage = $"Order {normalizedOrderNumber} checked for '{item.Name}'. No purchase needed because stock ({currentStock}) already meets requirement ({requirementAmount}).";
		}

		return RedirectToPage();
	}

	private async Task LoadItemsAsync()
	{
		MaintenanceItems = await _context.MaintenanceItems
			.OrderBy(m => m.Name)
			.ToListAsync();
	}

	private static string NormalizeOrderNumber(string? orderNumber)
	{
		return string.IsNullOrWhiteSpace(orderNumber) ? "N/A" : orderNumber.Trim();
	}
}
