namespace PharmacyApi.Models;

public class Sale
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice => Math.Round(Quantity * UnitPrice, 2);
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
}
