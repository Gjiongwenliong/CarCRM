using CarCRM.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PartsPurchaseRecord = CarCRM.Models.PartsPurchase;

namespace CarCRM.Pages.PartsPurchase;

public class StockAfterPurchaseModel : PageModel
{
	private readonly CarCRMContext _context;

	public StockAfterPurchaseModel(CarCRMContext context)
	{
		_context = context;
	}

	[BindProperty]
	public StockAfterPurchaseInput Input { get; set; } = new();

	[TempData]
	public string? StatusMessage { get; set; }

	public async Task OnGetAsync()
	{
		await BuildInputLinesAsync();
	}

	public async Task<IActionResult> OnPostAsync()
	{
		if (!ModelState.IsValid)
		{
			await BuildInputLinesAsync(Input.Lines.ToDictionary(l => l.MaintenanceItemId, l => l.PurchasedQuantity));
			return Page();
		}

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
			await BuildInputLinesAsync(Input.Lines.ToDictionary(l => l.MaintenanceItemId, l => l.PurchasedQuantity));
			return Page();
		}

		var normalizedOrderNumber = NormalizeOrderNumber(Input.OrderNumber);
		var normalizedNote = string.IsNullOrWhiteSpace(Input.Note) ? null : Input.Note.Trim();
		var totalPurchased = 0;

		await using var transaction = await _context.Database.BeginTransactionAsync();

		foreach (var item in items)
		{
			var purchaseQuantity = requested[item.Id];
			var purchase = new PartsPurchaseRecord
			{
				OrderNumber = normalizedOrderNumber,
				Quantity = purchaseQuantity,
				MaintenanceItemId = item.Id,
				PurchasedAtUtc = DateTime.UtcNow,
				Note = normalizedNote
			};

			purchase.ApplyToStock(item);
			_context.PartsPurchases.Add(purchase);
			totalPurchased += purchaseQuantity;
		}

		await _context.SaveChangesAsync();
		await transaction.CommitAsync();

		StatusMessage = $"Purchase order {normalizedOrderNumber} processed successfully. Added {totalPurchased} unit(s) to stock across {items.Count} maintenance item(s).";
		return RedirectToPage();
	}

	private async Task BuildInputLinesAsync(Dictionary<int, int>? existingQuantities = null)
	{
		var items = await _context.MaintenanceItems
			.OrderBy(m => m.Name)
			.Select(m => new { m.Id, m.Name, m.Stock })
			.ToListAsync();

		Input ??= new StockAfterPurchaseInput();
		Input.Lines = items.Select(item => new StockAfterPurchaseLineInput
		{
			MaintenanceItemId = item.Id,
			MaintenanceItemName = item.Name,
			CurrentStock = item.Stock,
			PurchasedQuantity = existingQuantities != null && existingQuantities.TryGetValue(item.Id, out var qty) ? qty : 0
		}).ToList();
	}

	private static string NormalizeOrderNumber(string? orderNumber)
	{
		return string.IsNullOrWhiteSpace(orderNumber) ? "N/A" : orderNumber.Trim();
	}
}