namespace CarCRM.Models;

public static class ServiceRevenueMapping
{
    public static void ApplyFromServiceRecord(
        ServiceRevenue revenue,
        ServiceRecord record)
    {
        revenue.ServiceDate = record.ServiceDate;
        revenue.PostedCost = record.Cost;
        revenue.PartCost = record.MaintenanceItem.RawCost;
        revenue.LaborCost = record.MaintenanceItem.HumanCost;
        revenue.EstimatedExpense = revenue.PartCost + revenue.LaborCost;
        revenue.EstimatedProfit = revenue.Revenue - revenue.PostedCost;
        revenue.CustomerName = record.Customer?.Name ?? record.Car.Customer?.Name ?? "-";
        revenue.CarName = record.Car.DisplayName;
        revenue.MaintenanceItemName = record.MaintenanceItem.Name;
    }
}
