namespace RhythmLab.Domain;

public sealed record ModeResult(int Samples, int? FirstDetection, int? Delay);
public sealed record Comparison(ModeResult Fixed, ModeResult Adaptive, double SavingPercent);

public static class Simulator
{
    public static Comparison Compare(Experiment experiment)
    {
        var baseline = Run(experiment, adaptive: false);
        var adaptive = Run(experiment, adaptive: true);
        var saving = 100.0 * (baseline.Samples - adaptive.Samples) / baseline.Samples;
        return new Comparison(baseline, adaptive, saving);
    }

    private static ModeResult Run(Experiment experiment, bool adaptive)
    {
        const int threshold = 100;
        const int recoveryReads = 3;
        var samples = 0;
        var consecutiveNormal = recoveryReads;
        int? firstDetection = null;

        for (var time = 0; time < experiment.Duration;)
        {
            samples++;
            var inEpisode = time >= experiment.EpisodeStart &&
                            time < experiment.EpisodeStart + experiment.EpisodeLength;
            var syntheticPulse = inEpisode ? 125 : 72 + time % 5;
            if (syntheticPulse >= threshold)
            {
                firstDetection ??= time;
                consecutiveNormal = 0;
            }
            else
            {
                consecutiveNormal = Math.Min(recoveryReads, consecutiveNormal + 1);
            }

            time += adaptive && consecutiveNormal == recoveryReads ? experiment.QuietInterval : 1;
        }

        return new ModeResult(samples, firstDetection, firstDetection - experiment.EpisodeStart);
    }
}
