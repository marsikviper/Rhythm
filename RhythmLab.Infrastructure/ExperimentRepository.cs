using Microsoft.EntityFrameworkCore;
using RhythmLab.Domain;

namespace RhythmLab.Infrastructure;

public sealed class LabDbContext(DbContextOptions<LabDbContext> options) : DbContext(options)
{
    public DbSet<Experiment> Experiments => Set<Experiment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Experiment>().Property(x => x.Name).IsRequired().HasMaxLength(80);
    }
}

public sealed class ExperimentRepository(LabDbContext database) : IExperimentRepository
{
    public async Task<IReadOnlyList<Experiment>> ListAsync(CancellationToken cancellationToken) =>
        await database.Experiments.AsNoTracking().OrderBy(x => x.Id).ToListAsync(cancellationToken);

    public Task<Experiment?> FindAsync(int id, CancellationToken cancellationToken) =>
        database.Experiments.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(Experiment experiment, CancellationToken cancellationToken)
    {
        database.Experiments.Add(experiment);
        await database.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Experiment experiment, CancellationToken cancellationToken)
    {
        database.Experiments.Update(experiment);
        await database.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Experiment experiment, CancellationToken cancellationToken)
    {
        database.Experiments.Remove(experiment);
        await database.SaveChangesAsync(cancellationToken);
    }
}
