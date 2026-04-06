using PharmacyApi.Data.Stores;
using PharmacyApi.DTOs;
using PharmacyApi.Models;

namespace PharmacyApi.Services;

public class MedicineService : IMedicineService
{
    private readonly IDataStore<Medicine> _store;

    public MedicineService(IDataStore<Medicine> store)
    {
        _store = store;
    }

    public async Task<IEnumerable<Medicine>> GetAllAsync()
    {
        return await _store.ReadAllAsync();
    }

    public async Task<Medicine?> GetByIdAsync(Guid id)
    {
        var medicines = await _store.ReadAllAsync();
        return medicines.FirstOrDefault(m => m.Id == id);
    }

    public async Task<Medicine> AddAsync(CreateMedicineRequest request)
    {
        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Notes = request.Notes,
            ExpiryDate = request.ExpiryDate,
            Quantity = request.Quantity,
            Price = Math.Round(request.Price, 2),
            Brand = request.Brand
        };

        return await _store.UpdateAsync(medicines =>
        {
            medicines.Add(medicine);
            return medicine;
        });
    }

    public async Task<Medicine?> UpdateAsync(Guid id, UpdateMedicineRequest request)
    {
        return await _store.UpdateAsync(medicines =>
        {
            var index = medicines.FindIndex(m => m.Id == id);
            if (index == -1) return null;

            var medicine = medicines[index];
            medicine.FullName = request.FullName;
            medicine.Notes = request.Notes;
            medicine.ExpiryDate = request.ExpiryDate;
            medicine.Quantity = request.Quantity;
            medicine.Price = Math.Round(request.Price, 2);
            medicine.Brand = request.Brand;

            medicines[index] = medicine;
            return (Medicine?)medicine;
        });
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _store.UpdateAsync(medicines =>
        {
            return medicines.RemoveAll(m => m.Id == id) > 0;
        });
    }

    public async Task<IEnumerable<Medicine>> SearchAsync(string query)
    {
        var medicines = await _store.ReadAllAsync();
        if (string.IsNullOrWhiteSpace(query)) return medicines;

        return medicines.Where(m =>
            m.FullName.Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<bool> ReduceStockAsync(Guid id, int quantity)
    {
        return await _store.UpdateAsync(medicines =>
        {
            var medicine = medicines.FirstOrDefault(m => m.Id == id);
            if (medicine == null || medicine.Quantity < quantity) return false;

            medicine.Quantity -= quantity;
            return true;
        });
    }
}
