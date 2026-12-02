//According to general sales inventory, implement following field to maintain accurate stock records: Car Model, Quantity, Price, Supplier, and Date of Entry to trace inventory changing behavior
public class Inventory
{
    public string CarModel { get; set; } = string.Empty;
    // there should be a foreign key bind to Parts of maintenance
    public int PartId { get; set; } // foreign key to Parts of maintenance
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string Supplier { get; set; } = string.Empty;
    public DateTime DateOfEntry { get; set; }
    
    //using a memo field to record additional notes or remarks about the inventory entry
    public string Memo { get; set; } = string.Empty;    
}