namespace Bristol.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal TotalAmount { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
}
