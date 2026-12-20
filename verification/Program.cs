using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Mto.Domain.Model;
using Mto.Domain.Repositories;
using Mto.Infrastructure;
using Mto.Infrastructure.Data;

// Отдельная уникальная база: рабочая Mto не изменяется.
var database = $"Mto_Verification_{Guid.NewGuid():N}";
var connection = $"Server=(localdb)\\MSSQLLocalDB;Database={database};Integrated Security=true;TrustServerCertificate=true";
var services = new ServiceCollection().AddInfrastructure(connection);
await using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
await using var scope = provider.CreateAsyncScope();
var context = scope.ServiceProvider.GetRequiredService<Context>();
var assets = scope.ServiceProvider.GetRequiredService<IAssetRepository>();
var rooms = scope.ServiceProvider.GetRequiredService<IRepository<Room>>();
var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
var passed = 0;

void Check(bool condition, string description)
{
    if (!condition) throw new InvalidOperationException(description);
    Console.WriteLine($"PASS: {description}");
    passed++;
}

async Task RejectDatabaseChange(Func<Task> action, string description)
{
    try
    {
        await action();
    }
    catch (DbUpdateException)
    {
        context.ChangeTracker.Clear();
        Check(true, description);
        return;
    }
    throw new InvalidOperationException($"Constraint did not reject change: {description}");
}

try
{
    Check(context.Model.GetEntityTypes().Count() == 7, "EF maps exactly seven domain entities");
    Check(ReferenceEquals(context, unitOfWork), "Repositories and UnitOfWork share the scoped Context");
    await context.Database.MigrateAsync();
    Check(!(await context.Database.GetPendingMigrationsAsync()).Any(), "Initial migration applied to SQL Server LocalDB");

    var category = new AssetCategory("Компьютерное оборудование", "Учебные ПК");
    var employee = new Employee("Иванов Иван Иванович", "Лаборант", "lab@example.org");
    var firstRoom = new Room("101", "1", 20);
    var secondRoom = new Room("202", "1", 30);
    var product = new SoftwareProduct("Учебное ПО", "1.0", "Учебная лицензия");
    await scope.ServiceProvider.GetRequiredService<IRepository<AssetCategory>>().AddAsync(category);
    await scope.ServiceProvider.GetRequiredService<IRepository<Employee>>().AddAsync(employee);
    await rooms.AddAsync(firstRoom);
    await rooms.AddAsync(secondRoom);
    await scope.ServiceProvider.GetRequiredService<IRepository<SoftwareProduct>>().AddAsync(product);
    await unitOfWork.SaveChangesAsync();

    var asset = new Asset("MTO-007", "Учебный компьютер", AssetCondition.Available, category.Id);
    await assets.AddAsync(asset);
    await unitOfWork.SaveChangesAsync();
    var assetId = asset.Id;
    var categoryId = category.Id;
    var productId = product.Id;
    var employeeId = employee.Id;
    var firstRoomId = firstRoom.Id;
    var secondRoomId = secondRoom.Id;
    context.ChangeTracker.Clear();

    asset = await assets.GetByIdAsync(assetId) ?? throw new InvalidOperationException("Asset not found");
    Check(asset.RoomId is null && asset.ResponsibleEmployeeId is null && asset.Category.Id == categoryId,
        "Create/read: optional room and employee, required category");

    firstRoom = await rooms.GetByIdAsync(firstRoomId) ?? throw new InvalidOperationException();
    asset.MoveTo(firstRoom, new DateTime(2026, 10, 20), "Первичное размещение");
    asset.AssignResponsibleEmployee(employeeId);
    await unitOfWork.SaveChangesAsync();
    context.ChangeTracker.Clear();
    asset = (await assets.GetByIdAsync(assetId))!;
    Check(asset.RoomId == firstRoomId && asset.Transfers.Single().FromRoomId is null,
        "Initial placement saves location and history together");

    secondRoom = (await rooms.GetByIdAsync(secondRoomId))!;
    asset.MoveTo(secondRoom, new DateTime(2026, 10, 21), "Переоснащение");
    await unitOfWork.SaveChangesAsync();
    context.ChangeTracker.Clear();
    asset = (await assets.GetByInventoryNumberAsync("MTO-007"))!;
    Check(asset.RoomId == secondRoomId && asset.Transfers.Count == 2 &&
        asset.Transfers.Any(x => x.FromRoomId == firstRoomId && x.ToRoomId == secondRoomId),
        "Transfer round trip preserves both foreign keys and current location");

    asset.UpdateDetails("MTO-007", "Обновлённый компьютер", AssetCondition.InUse, categoryId);
    Check(await assets.UpdateAsync(asset), "Repository update finds existing asset");
    await unitOfWork.SaveChangesAsync();
    context.ChangeTracker.Clear();
    Check((await assets.GetByIdAsync(assetId))!.Condition == AssetCondition.InUse, "Update persists after reload");
    Check((await assets.FindAsync(secondRoomId, categoryId, employeeId)).Count == 1, "Filters combine room, category and employee");

    var installation = new SoftwareInstallation(assetId, productId, new DateTime(2026, 10, 22), "Installed");
    var installations = scope.ServiceProvider.GetRequiredService<IRepository<SoftwareInstallation>>();
    await installations.AddAsync(installation);
    await unitOfWork.SaveChangesAsync();
    context.ChangeTracker.Clear();
    Check((await assets.GetByIdAsync(assetId))!.Installations.Single().SoftwareProduct.Name == "Учебное ПО",
        "Software installation and product navigations load correctly");

    await RejectDatabaseChange(async () =>
    {
        await assets.AddAsync(new Asset("MTO-007", "Дубликат", AssetCondition.Available, categoryId));
        await unitOfWork.SaveChangesAsync();
    }, "Unique inventory number is enforced by SQL Server");

    await RejectDatabaseChange(async () =>
    {
        await assets.AddAsync(new Asset("MTO-INVALID", "Неверная категория", AssetCondition.Available, Guid.NewGuid()));
        await unitOfWork.SaveChangesAsync();
    }, "Nonexistent category is rejected by foreign key");

    await RejectDatabaseChange(async () =>
    {
        await rooms.DeleteAsync(firstRoomId);
        await unitOfWork.SaveChangesAsync();
    }, "Room referenced by transfer history cannot be deleted");

    var disposableRoom = new Room("999", "Тест", 0);
    await rooms.AddAsync(disposableRoom);
    await unitOfWork.SaveChangesAsync();
    Check((await rooms.GetAllAsync()).Count == 3, "Generic repository lists entities");
    Check(await rooms.DeleteAsync(disposableRoom.Id), "Generic repository stages delete");
    await unitOfWork.SaveChangesAsync();
    context.ChangeTracker.Clear();
    Check(await rooms.GetByIdAsync(disposableRoom.Id) is null, "Delete persists after reload");
    Check(!await rooms.DeleteAsync(Guid.NewGuid()), "Deleting missing entity returns false");

    // Ошибка вставки истории должна откатить и UPDATE текущего размещения.
    asset = (await assets.GetByIdAsync(assetId))!;
    var phantomRoom = new Room("404", "Тест", 0);
    asset.MoveTo(phantomRoom, new DateTime(2026, 10, 23), "Несуществующая аудитория");
    context.Entry(phantomRoom).State = EntityState.Unchanged;
    await RejectDatabaseChange(async () => { await unitOfWork.SaveChangesAsync(); }, "Invalid transfer transaction is rejected");
    asset = (await assets.GetByIdAsync(assetId))!;
    Check(asset.RoomId == secondRoomId && asset.Transfers.Count == 2, "Failed transfer rolls back both location and history");

    Console.WriteLine($"SUCCESS: {passed} checks passed.");
}
finally
{
    context.ChangeTracker.Clear();
    await context.Database.EnsureDeletedAsync();
    Console.WriteLine($"Temporary verification database deleted: {database}");
}
