using System.ComponentModel.DataAnnotations;

namespace PharmacyApi.DTOs;

public class CreateMedicineRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;

    [Required]
    public DateTime ExpiryDate { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    [Range(0, (double)decimal.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Brand { get; set; } = string.Empty;
}

public class UpdateMedicineRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;

    [Required]
    public DateTime ExpiryDate { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    [Range(0, (double)decimal.MaxValue)]
    public decimal Price { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Brand { get; set; } = string.Empty;
}
