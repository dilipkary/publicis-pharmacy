using PharmacyApi.Data.Stores;
using PharmacyApi.DTOs;
using PharmacyApi.Models;

namespace PharmacyApi.Services;

public class SaleService : ISaleService
{
    private readonly IDataStore<Sale> _store;
    private readonly IMedicineService _medicineService;

    public SaleService(IDataStore<Sale> store, IMedicineService medicineService)
    {
        _store = store;
        _medicineService = medicineService;
    }

    public async Task<IEnumerable<Sale>> GetAllAsync()
    {
        return await _store.ReadAllAsync();
    }

    public async Task<Sale> AddAsync(CreateSaleRequest request)
    {
        var medicine = await _medicineService.GetByIdAsync(request.MedicineId);
        if (medicine == null)
            throw new KeyNotFoundException("Medicine not found.");

        if (medicine.Quantity < request.Quantity)
            throw new InvalidOperationException("Insufficient stock.");

        var reduced = await _medicineService.ReduceStockAsync(request.MedicineId, request.Quantity);
        if (!reduced)
            throw new InvalidOperationException("Failed to reduce stock. The item may have been modified concurrently.");

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            MedicineId = request.MedicineId,
            MedicineName = medicine.FullName,
            Quantity = request.Quantity,
            UnitPrice = medicine.Price,
            SaleDate = DateTime.UtcNow
        };

        return await _store.UpdateAsync(sales =>
        {
            sales.Add(sale);
            return sale;
        });
    }
}
