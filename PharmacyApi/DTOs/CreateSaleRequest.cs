using System.ComponentModel.DataAnnotations;

namespace PharmacyApi.DTOs;

public class CreateSaleRequest
{
    [Required]
    public Guid MedicineId { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; }
}
