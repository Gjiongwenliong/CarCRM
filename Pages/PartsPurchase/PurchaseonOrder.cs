using System.ComponentModel.DataAnnotations;
using PartsPurchaseModel = CarCRM.Models.PartsPurchase;

namespace CarCRM.Pages.PartsPurchase;

public class PurchaseonOrderInput
{
	[StringLength(100)]
	public string? OrderNumber { get; set; }

	[StringLength(500)]
	public string? Note { get; set; }

	[MinLength(1, ErrorMessage = "At least one maintenance item is required.")]
	public List<PurchaseonOrderLineInput> Lines { get; set; } = [];
}

public class PurchaseonOrderLineInput
{
	public int MaintenanceItemId { get; set; }

	public string MaintenanceItemName { get; set; } = string.Empty;

	public int CurrentStock { get; set; }

	[Range(0, int.MaxValue, ErrorMessage = "Purchased quantity must be zero or greater.")]
	public int PurchasedQuantity { get; set; }
}
