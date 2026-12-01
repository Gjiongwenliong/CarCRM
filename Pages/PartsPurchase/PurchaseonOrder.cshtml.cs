using CarCRM.Data;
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
			ModelState.AddModelError(string.Empty, "No maintenance items found for redemption.");
			await BuildInputLinesAsync();
			return Page();
		}

		var requested = Input.Lines
			.Where(l => l.OrderedQuantity > 0)
			.ToDictionary(l => l.MaintenanceItemId, l => l.OrderedQuantity);

		if (requested.Count == 0)
		{
			ModelState.AddModelError(string.Empty, "Please enter at least one ordered quantity greater than 0.");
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

		var errors = new List<string>();
		foreach (var item in items)
		{
			var redeemQuantity = requested[item.Id];
			if (redeemQuantity > item.Stock)
			{
				errors.Add($"{item.Name}: ordered quantity {redeemQuantity} exceeds stock {item.Stock}.");
			}
		}

		if (errors.Count > 0)
		{
			foreach (var error in errors)
			{
				ModelState.AddModelError(string.Empty, error);
			}

			await BuildInputLinesAsync(Input.Lines.ToDictionary(l => l.MaintenanceItemId, l => l.OrderedQuantity));
			return Page();
		}

		var totalRedeemed = 0;
		foreach (var item in items)
		{
			var redeemQuantity = requested[item.Id];
			item.Stock -= redeemQuantity;
			totalRedeemed += redeemQuantity;
		}

		await _context.SaveChangesAsync();

		var orderNo = string.IsNullOrWhiteSpace(Input.OrderNumber) ? "N/A" : Input.OrderNumber.Trim();
		StatusMessage = $"Order {orderNo} processed. Redeemed {totalRedeemed} unit(s) from stock across {items.Count} maintenance item(s).";

		return RedirectToPage();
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
			OrderedQuantity = existingQuantities != null && existingQuantities.TryGetValue(item.Id, out var qty) ? qty : 0
		}).ToList();
	}
}
