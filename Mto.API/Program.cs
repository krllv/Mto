using Microsoft.EntityFrameworkCore;
using Mto.Infrastructure;
using Mto.Infrastructure.Data;
using Mto.Domain.Model;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("Database")!);
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Context>();
    await db.Database.MigrateAsync();
    if (app.Configuration.GetValue<bool>("Demo") && !await db.Rooms.AnyAsync() && !await db.AssetCategories.AnyAsync())
    {
        var a = new Room("301","А",24);
        var b = new Room("405","Б",30);
        var pc = new AssetCategory("Компьютерное оборудование","Рабочие станции и ноутбуки");
        var furniture = new AssetCategory("Мебель","Столы и кресла");
        var av = new AssetCategory("Мультимедиа","Проекционное оборудование");
        var staff = new Employee("Волкова Елена Игоревна","Лаборант","volkova@example.org");
        var device = new Asset("ПК-001","Рабочая станция",AssetCondition.InUse,pc.Id,a.Id,staff.Id);
        var product = new SoftwareProduct("LibreOffice","24.8","MPL 2.0");
        db.AddRange(a,b,pc,furniture,av,staff,device,product,
            new Asset("МБ-014","Стол преподавателя",AssetCondition.InUse,furniture.Id,b.Id,staff.Id),
            new Asset("АВ-008","Проектор Epson",AssetCondition.UnderRepair,av.Id,b.Id),
            new Asset("ПК-002","Ноутбук Lenovo",AssetCondition.Available,pc.Id,a.Id,staff.Id),
            new SoftwareInstallation(device.Id,product.Id,new DateTime(2026,9,1),"Активна"));
        await db.SaveChangesAsync();
    }
}
app.Use(async (ctx,next) =>
{
    try { await next(); }
    catch (Exception e) when (e is ArgumentException or InvalidOperationException or DbUpdateException)
    {
        ctx.Response.StatusCode = e is ArgumentException ? 400 : 409;
        await ctx.Response.WriteAsJsonAsync(new { error = e switch
        {
            DbUpdateException => "Проверьте уникальность номера и ссылки на другие записи. Связанные записи удалить нельзя.",
            ArgumentException => "Проверьте обязательные поля, длину текста и числовые значения.",
            _ => e.Message
        }});
    }
});
app.MapControllers();
app.Run();

