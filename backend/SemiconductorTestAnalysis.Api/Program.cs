using Microsoft.EntityFrameworkCore;
using SemiconductorTestAnalysis.Api.Data;
using SemiconductorTestAnalysis.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 依設定選擇 SQLite (offline) 或 MySQL (online)
var dbProvider = builder.Configuration["Database:Provider"] ?? "Sqlite";
var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

if (string.Equals(dbProvider, "MySql", StringComparison.OrdinalIgnoreCase))
{
    var conn = builder.Configuration.GetConnectionString("MySql") ?? builder.Configuration["Database:MySqlConnection"];
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseMySql(conn, ServerVersion.AutoDetect(conn)));
}
else
{
    var conn = builder.Configuration.GetConnectionString("Sqlite") ?? builder.Configuration["Database:SqliteConnection"];
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(conn));
}

builder.Services.AddScoped<IStdfRecordReader, StdfRecordReaderStub>();
builder.Services.AddScoped<IStdfImportService, StdfImportService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// 套用 migrations 並種子範例資料（若無 Lot）
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await db.Database.MigrateAsync();
        await DbSeed.SeedIfEmptyAsync(db);
    }
    catch (Exception ex)
    {
        var msg = ex.Message.Contains("no such table", StringComparison.OrdinalIgnoreCase)
            ? "資料表不存在（資料庫可能與 migration 不同步）。請刪除專案目錄下的 stdf_analysis.db、stdf_analysis.db-shm、stdf_analysis.db-wal 後重新執行 dotnet run。"
            : "資料庫 migration 或種子失敗：" + ex.Message;
        throw new InvalidOperationException(msg, ex);
    }
}

app.Run();
