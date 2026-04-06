using PharmacyApi.DTOs;
using PharmacyApi.Models;

namespace PharmacyApi.Services;

public interface IMedicineService
{
    Task<IEnumerable<Medicine>> GetAllAsync();
    Task<Medicine?> GetByIdAsync(Guid id);
    Task<Medicine> AddAsync(CreateMedicineRequest request);
    Task<Medicine?> UpdateAsync(Guid id, UpdateMedicineRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<Medicine>> SearchAsync(string query);
    Task<bool> ReduceStockAsync(Guid id, int quantity);
}
