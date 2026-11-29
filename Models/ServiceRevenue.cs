namespace CarCRM.Models;

public class ServiceRevenue
{
    public int Id { get; set; }
    public int ServiceRecordId { get; set; }
    public DateTime ServiceDate { get; set; }
    public decimal PostedCost { get; set; }
    public decimal Revenue { get; set; }
    public decimal PartCost { get; set; }
    public decimal LaborCost { get; set; }
    public decimal EstimatedExpense { get; set; }
    public decimal EstimatedProfit { get; set; }
    public string CustomerName { get; set; } = "-";
    public string CarName { get; set; } = "-";
    public string MaintenanceItemName { get; set; } = "-";
}
