using System.ComponentModel.DataAnnotations;

namespace CarCRM.Models;

public class PartsPurchase
{
	public int Id { get; set; }

	[StringLength(100)]
	public string OrderNumber { get; set; } = "N/A";

	[Range(1, int.MaxValue, ErrorMessage = "Purchase quantity must be greater than 0.")]
	public int Quantity { get; set; }

	public DateTime PurchasedAtUtc { get; set; } = DateTime.UtcNow;

	[StringLength(200)]
	public string? Note { get; set; }

	public int MaintenanceItemId { get; set; }

	public MaintenanceItem MaintenanceItem { get; set; } = null!;

	public void ApplyToStock(MaintenanceItem item)
	{
		item.Stock += Quantity;
	}
}
