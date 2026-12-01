namespace CarCRM.Models;

public class MaintenanceItem
{
    public int Id { get; set; }

    // Material and labor cost components.
    public decimal RawCost { get; set; }
    public decimal HumanCost { get; set; }

    // 維修項目名稱（例如：機油更換、火星塞、皮帶）
    public string Name { get; set; } = null!;

    // Suggested charge for this maintenance item.
    public decimal SuggestedServiceCost { get; set; } = 100m;

    // 建議里程（例如：每 5000 km 換機油）
    public int? IntervalMileage { get; set; }

    // 建議月份（例如：每 6 個月換機油）
    public int? IntervalMonths { get; set; }

    // 加入一個庫存個數的欄位, 當進貨 purchase 時累加, 當 ServiceRecord 產生時扣減
    public int Stock { get; set; }

    // Single source of truth for stock status.
    public bool IsStockAvailable => Stock > 0;
    public bool NeedsRestock => !IsStockAvailable;

    // 計算總成本（原料成本 + 人工成本）
    public decimal TotalCost => RawCost + HumanCost;

    // 計算建議售價與總成本的差額
    public decimal Profit => SuggestedServiceCost - TotalCost;

    // 計算建議售價與總成本的利潤率
    public decimal ProfitMargin => SuggestedServiceCost == 0 ? 0 : Profit / SuggestedServiceCost;

    // 判斷是否有利潤
    public bool HasProfit => Profit > 0;

    public ICollection<PartsPurchase> PartsPurchases { get; set; } = [];
}
   