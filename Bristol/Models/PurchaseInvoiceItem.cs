namespace Bristol.Models;

public class PurchaseInvoiceItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }

    public int PurchaseInvoiceId { get; set; }
    public PurchaseInvoice? PurchaseInvoice { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }
}
