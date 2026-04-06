using PharmacyApi.DTOs;
using PharmacyApi.Models;

namespace PharmacyApi.Services;

public interface ISaleService
{
    Task<IEnumerable<Sale>> GetAllAsync();
    Task<Sale> AddAsync(CreateSaleRequest request);
}
