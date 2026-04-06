using Microsoft.EntityFrameworkCore;
using PharmacyApi.Models;

namespace PharmacyApi.Data.Seed;

public static class DatabaseSeeder
{
    public static void SeedDatabase(IServiceProvider services, IConfiguration config)
    {
        var dataStoreType = config.GetValue<string>("DataStore:Type") ?? "Json";
        if (!dataStoreType.Equals("Sql", StringComparison.OrdinalIgnoreCase)) return;

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PharmacyDbContext>();
        db.Database.Migrate();

        SeedMedicines(db);
        SeedUsers(db);
        SeedSales(db);
    }

    private static void SeedMedicines(PharmacyDbContext db)
    {
        if (db.Medicines.Any()) return;

        db.Medicines.AddRange(
            new Medicine { Id = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), FullName = "Paracetamol 500mg", Notes = "Common pain reliever and fever reducer", ExpiryDate = new DateTime(2026, 4, 20), Quantity = 150, Price = 4.99m, Brand = "GSK" },
            new Medicine { Id = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"), FullName = "Amoxicillin 250mg", Notes = "Antibiotic for bacterial infections", ExpiryDate = new DateTime(2027, 6, 15), Quantity = 120, Price = 12.50m, Brand = "Cipla" },
            new Medicine { Id = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012"), FullName = "Ibuprofen 400mg", Notes = "Anti-inflammatory pain reliever", ExpiryDate = new DateTime(2026, 4, 10), Quantity = 80, Price = 6.75m, Brand = "Advil" },
            new Medicine { Id = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123"), FullName = "Cetirizine 10mg", Notes = "Antihistamine for allergies", ExpiryDate = new DateTime(2027, 12, 1), Quantity = 200, Price = 3.25m, Brand = "Zyrtec" },
            new Medicine { Id = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"), FullName = "Metformin 500mg", Notes = "Used to treat type 2 diabetes", ExpiryDate = new DateTime(2027, 8, 20), Quantity = 95, Price = 8.99m, Brand = "Merck" },
            new Medicine { Id = Guid.Parse("f6a7b8c9-d0e1-2345-fab0-456789012345"), FullName = "Omeprazole 20mg", Notes = "Proton pump inhibitor for acid reflux", ExpiryDate = new DateTime(2027, 3, 10), Quantity = 175, Price = 7.50m, Brand = "AstraZeneca" },
            new Medicine { Id = Guid.Parse("17a8b9c0-d1e2-3456-ab01-567890123456"), FullName = "Aspirin 75mg", Notes = "Blood thinner and pain reliever", ExpiryDate = new DateTime(2027, 9, 25), Quantity = 300, Price = 2.99m, Brand = "Bayer" },
            new Medicine { Id = Guid.Parse("28b9c0d1-e2f3-4567-bc12-678901234567"), FullName = "Azithromycin 500mg", Notes = "Macrolide antibiotic for respiratory infections", ExpiryDate = new DateTime(2026, 11, 30), Quantity = 60, Price = 15.25m, Brand = "Pfizer" },
            new Medicine { Id = Guid.Parse("39c0d1e2-f3a4-5678-cd23-789012345678"), FullName = "Losartan 50mg", Notes = "Used to treat high blood pressure", ExpiryDate = new DateTime(2027, 5, 15), Quantity = 110, Price = 11.00m, Brand = "Merck" },
            new Medicine { Id = Guid.Parse("40d1e2f3-a4b5-6789-de34-890123456789"), FullName = "Atorvastatin 10mg", Notes = "Statin for lowering cholesterol", ExpiryDate = new DateTime(2027, 7, 20), Quantity = 140, Price = 9.75m, Brand = "Pfizer" },
            new Medicine { Id = Guid.Parse("51e2f3a4-b5c6-7890-ef45-901234567890"), FullName = "Ciprofloxacin 500mg", Notes = "Fluoroquinolone antibiotic for UTI and infections", ExpiryDate = new DateTime(2026, 6, 5), Quantity = 45, Price = 13.50m, Brand = "Cipla" },
            new Medicine { Id = Guid.Parse("62f3a4b5-c6d7-8901-fa56-012345678901"), FullName = "Pantoprazole 40mg", Notes = "Treats gastric ulcers and GERD", ExpiryDate = new DateTime(2027, 1, 18), Quantity = 90, Price = 6.25m, Brand = "Sun Pharma" }
        );
        db.SaveChanges();
    }

    private static void SeedUsers(PharmacyDbContext db)
    {
        if (db.Users.Any()) return;

        var seedHash = BCrypt.Net.BCrypt.HashPassword("Password123");
        db.Users.AddRange(
            new User { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Username = "admin1", PasswordHash = seedHash, Role = "Admin", CreatedAt = new DateTime(2026, 1, 10, 8, 0, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Username = "manager1", PasswordHash = seedHash, Role = "Manager", CreatedAt = new DateTime(2026, 1, 15, 9, 0, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Username = "manager2", PasswordHash = seedHash, Role = "Manager", CreatedAt = new DateTime(2026, 2, 1, 10, 0, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Username = "staff1", PasswordHash = seedHash, Role = "Staff", CreatedAt = new DateTime(2026, 2, 10, 11, 0, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Username = "staff2", PasswordHash = seedHash, Role = "Staff", CreatedAt = new DateTime(2026, 2, 15, 12, 0, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("66666666-6666-6666-6666-666666666666"), Username = "staff3", PasswordHash = seedHash, Role = "Staff", CreatedAt = new DateTime(2026, 3, 1, 8, 30, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("77777777-7777-7777-7777-777777777777"), Username = "pharmacist1", PasswordHash = seedHash, Role = "Staff", CreatedAt = new DateTime(2026, 3, 5, 9, 15, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("88888888-8888-8888-8888-888888888888"), Username = "pharmacist2", PasswordHash = seedHash, Role = "Manager", CreatedAt = new DateTime(2026, 3, 10, 10, 45, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("99999999-9999-9999-9999-999999999999"), Username = "supervisor1", PasswordHash = seedHash, Role = "Manager", CreatedAt = new DateTime(2026, 3, 15, 14, 0, 0, DateTimeKind.Utc) },
            new User { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Username = "intern1", PasswordHash = seedHash, Role = "Staff", CreatedAt = new DateTime(2026, 3, 20, 8, 0, 0, DateTimeKind.Utc) }
        );
        db.SaveChanges();
    }

    private static void SeedSales(PharmacyDbContext db)
    {
        if (db.Sales.Any()) return;

        db.Sales.AddRange(
            new Sale { Id = Guid.Parse("39e07fb9-e1d2-4d4a-bc53-723ef9f779ca"), MedicineId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"), MedicineName = "Paracetamol 500mg", Quantity = 3, UnitPrice = 4.99m, SaleDate = new DateTime(2026, 4, 1, 9, 15, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("1a2b3c4d-5e6f-7890-ab01-111111111111"), MedicineId = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901"), MedicineName = "Amoxicillin 250mg", Quantity = 2, UnitPrice = 12.50m, SaleDate = new DateTime(2026, 4, 1, 10, 30, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("2b3c4d5e-6f7a-8901-bc12-222222222222"), MedicineId = Guid.Parse("c3d4e5f6-a7b8-9012-cdef-123456789012"), MedicineName = "Ibuprofen 400mg", Quantity = 5, UnitPrice = 6.75m, SaleDate = new DateTime(2026, 4, 2, 11, 0, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("3c4d5e6f-7a8b-9012-cd23-333333333333"), MedicineId = Guid.Parse("d4e5f6a7-b8c9-0123-defa-234567890123"), MedicineName = "Cetirizine 10mg", Quantity = 10, UnitPrice = 3.25m, SaleDate = new DateTime(2026, 4, 2, 14, 20, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("4d5e6f7a-8b9c-0123-de34-444444444444"), MedicineId = Guid.Parse("e5f6a7b8-c9d0-1234-efab-345678901234"), MedicineName = "Metformin 500mg", Quantity = 1, UnitPrice = 8.99m, SaleDate = new DateTime(2026, 4, 3, 8, 45, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("5e6f7a8b-9c0d-1234-ef45-555555555555"), MedicineId = Guid.Parse("f6a7b8c9-d0e1-2345-fab0-456789012345"), MedicineName = "Omeprazole 20mg", Quantity = 4, UnitPrice = 7.50m, SaleDate = new DateTime(2026, 4, 3, 12, 10, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("6f7a8b9c-0d1e-2345-fa56-666666666666"), MedicineId = Guid.Parse("17a8b9c0-d1e2-3456-ab01-567890123456"), MedicineName = "Aspirin 75mg", Quantity = 8, UnitPrice = 2.99m, SaleDate = new DateTime(2026, 4, 3, 16, 30, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("7a8b9c0d-1e2f-3456-ab67-777777777777"), MedicineId = Guid.Parse("28b9c0d1-e2f3-4567-bc12-678901234567"), MedicineName = "Azithromycin 500mg", Quantity = 2, UnitPrice = 15.25m, SaleDate = new DateTime(2026, 4, 4, 9, 0, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("8b9c0d1e-2f3a-4567-bc78-888888888888"), MedicineId = Guid.Parse("39c0d1e2-f3a4-5678-cd23-789012345678"), MedicineName = "Losartan 50mg", Quantity = 3, UnitPrice = 11.00m, SaleDate = new DateTime(2026, 4, 4, 13, 45, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("9c0d1e2f-3a4b-5678-cd89-999999999999"), MedicineId = Guid.Parse("40d1e2f3-a4b5-6789-de34-890123456789"), MedicineName = "Atorvastatin 10mg", Quantity = 6, UnitPrice = 9.75m, SaleDate = new DateTime(2026, 4, 5, 10, 20, 0, DateTimeKind.Utc) },
            new Sale { Id = Guid.Parse("0d1e2f3a-4b5c-6789-deaf-aaaaaaaaaaaa"), MedicineId = Guid.Parse("51e2f3a4-b5c6-7890-ef45-901234567890"), MedicineName = "Ciprofloxacin 500mg", Quantity = 2, UnitPrice = 13.50m, SaleDate = new DateTime(2026, 4, 5, 15, 0, 0, DateTimeKind.Utc) }
        );
        db.SaveChanges();
    }
}
