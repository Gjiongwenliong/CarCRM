using CarCRM.Data;
using CarCRM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarCRM.Pages.PartsPurchase;

public class PurchaseonOrderModel : PageModel
{
	private readonly CarCRMContext _context;

	public PurchaseonOrderModel(CarCRMContext context)
	{
		_context = context;
	}

	[BindProperty]
	public PurchaseonOrderInput Input { get; set; } = new();

	[TempData]
	public string? StatusMessage { get; set; }

	public async Task OnGetAsync()
	{
		await BuildInputLinesAsync();
	}

	public async Task<IActionResult> OnPostAsync()
	{
		if (Input.Lines.Count == 0)
		{
			ModelState.AddModelError(string.Empty, "No maintenance items found.");
			await BuildInputLinesAsync();
			return Page();
		}

		var requested = Input.Lines
			.Where(l => l.PurchasedQuantity > 0)
			.ToDictionary(l => l.MaintenanceItemId, l => l.PurchasedQuantity);

		if (requested.Count == 0)
		{
			ModelState.AddModelError(string.Empty, "Please enter at least one purchased quantity greater than 0.");
			await BuildInputLinesAsync();
			return Page();
		}

		var itemIds = requested.Keys.ToList();
		var items = await _context.MaintenanceItems
			.Where(m => itemIds.Contains(m.Id))
			.ToListAsync();

		if (items.Count != requested.Count)
		{
			ModelState.AddModelError(string.Empty, "Some maintenance items were not found. Please refresh and try again.");
			await BuildInputLinesAsync();
			return Page();
		}

		using var transaction = await _context.Database.BeginTransactionAsync();
		try
		{
			var totalPurchased = 0;
			var purchaseRecords = new List<CarCRM.Models.PartsPurchase>();

			foreach (var item in items)
			{
				var purchaseQuantity = requested[item.Id];
				
				// Create purchase record
				var purchase = new CarCRM.Models.PartsPurchase
				{
					OrderNumber = string.IsNullOrWhiteSpace(Input.OrderNumber) ? "N/A" : Input.OrderNumber.Trim(),
					Quantity = purchaseQuantity,
					MaintenanceItemId = item.Id,
					PurchasedAtUtc = DateTime.UtcNow,
					Note = Input.Note
				};

				purchaseRecords.Add(purchase);
				_context.PartsPurchases.Add(purchase);
				totalPurchased += purchaseQuantity;
			}

			await _context.SaveChangesAsync();

			// After saving purchase records, increment stock for all items
			foreach (var item in items)
			{
				var purchaseQuantity = requested[item.Id];
				item.Stock += purchaseQuantity;
			}

			await _context.SaveChangesAsync();

			// Commit transaction
			await transaction.CommitAsync();

			var orderNo = string.IsNullOrWhiteSpace(Input.OrderNumber) ? "N/A" : Input.OrderNumber.Trim();
			StatusMessage = $"Purchase Order {orderNo} processed successfully. Added {totalPurchased} unit(s) to stock across {items.Count} maintenance item(s).";

			return RedirectToPage();
		}
		catch (Exception ex)
		{
			await transaction.RollbackAsync();
			ModelState.AddModelError(string.Empty, $"An error occurred while processing the purchase order: {ex.Message}");
			await BuildInputLinesAsync(Input.Lines.ToDictionary(l => l.MaintenanceItemId, l => l.PurchasedQuantity));
			return Page();
		}
	}

	private async Task BuildInputLinesAsync(Dictionary<int, int>? existingQuantities = null)
	{
		var items = await _context.MaintenanceItems
			.OrderBy(m => m.Name)
			.Select(m => new { m.Id, m.Name, m.Stock })
			.ToListAsync();

		Input ??= new PurchaseonOrderInput();
		Input.Lines = items.Select(item => new PurchaseonOrderLineInput
		{
			MaintenanceItemId = item.Id,
			MaintenanceItemName = item.Name,
			CurrentStock = item.Stock,
			PurchasedQuantity = existingQuantities != null && existingQuantities.TryGetValue(item.Id, out var qty) ? qty : 0
		}).ToList();
	}
}
