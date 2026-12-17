using System.ComponentModel.DataAnnotations;

namespace RhythmLab.Domain;

public sealed class ExperimentSettings(string name, int duration, int quietInterval,
    int episodeStart, int episodeLength)
{
    [Required, StringLength(80)]
    public string Name { get; } = name;

    [Range(30, 3600)]
    public int Duration { get; } = duration;

    [Range(2, 30)]
    public int QuietInterval { get; } = quietInterval;

    [Range(1, 3599)]
    public int EpisodeStart { get; } = episodeStart;

    [Range(1, 3599)]
    public int EpisodeLength { get; } = episodeLength;

    [System.Text.Json.Serialization.JsonIgnore]
    public bool EpisodeFits => (long)EpisodeStart + EpisodeLength <= Duration;
}

public sealed class Experiment
{
    public int Id { get; private set; }
    public string Name { get; private set; } = "";
    public int Duration { get; private set; }
    public int QuietInterval { get; private set; }
    public int EpisodeStart { get; private set; }
    public int EpisodeLength { get; private set; }

    private Experiment() { }

    public Experiment(ExperimentSettings settings) => Configure(settings);

    public void Configure(ExperimentSettings settings)
    {
        Validator.ValidateObject(settings, new ValidationContext(settings), validateAllProperties: true);
        if (!settings.EpisodeFits)
            throw new ValidationException("Эпизод должен целиком помещаться в длительность опыта.");

        Name = settings.Name.Trim();
        Duration = settings.Duration;
        QuietInterval = settings.QuietInterval;
        EpisodeStart = settings.EpisodeStart;
        EpisodeLength = settings.EpisodeLength;
    }
}

public interface IExperimentRepository
{
    Task<IReadOnlyList<Experiment>> ListAsync(CancellationToken cancellationToken);
    Task<Experiment?> FindAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Experiment experiment, CancellationToken cancellationToken);
    Task UpdateAsync(Experiment experiment, CancellationToken cancellationToken);
    Task DeleteAsync(Experiment experiment, CancellationToken cancellationToken);
}
