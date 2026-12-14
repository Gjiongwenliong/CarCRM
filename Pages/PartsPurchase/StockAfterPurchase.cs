using System.ComponentModel.DataAnnotations;

namespace CarCRM.Pages.PartsPurchase;

public class StockAfterPurchaseInput
{
	[StringLength(100)]
	public string? OrderNumber { get; set; }

	[StringLength(200)]
	public string? Note { get; set; }

	[MinLength(1, ErrorMessage = "At least one maintenance item is required.")]
	public List<StockAfterPurchaseLineInput> Lines { get; set; } = [];
}

public class StockAfterPurchaseLineInput
{
	public int MaintenanceItemId { get; set; }

	public string MaintenanceItemName { get; set; } = string.Empty;

	public int CurrentStock { get; set; }

	[Range(0, int.MaxValue, ErrorMessage = "Purchased quantity must be zero or greater.")]
	public int PurchasedQuantity { get; set; }

	public int StockAfterPurchase => CurrentStock + PurchasedQuantity;
}
