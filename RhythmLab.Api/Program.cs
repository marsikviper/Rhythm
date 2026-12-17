using Microsoft.EntityFrameworkCore;
using RhythmLab.Domain;
using RhythmLab.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<LabDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Lab") ?? "Data Source=rhythmlab.db"));
builder.Services.AddScoped<IExperimentRepository, ExperimentRepository>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<LabDbContext>().Database.EnsureCreatedAsync();
}

app.MapControllers();
app.Run();
