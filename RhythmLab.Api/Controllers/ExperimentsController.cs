using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RhythmLab.Domain;

namespace RhythmLab.Api.Controllers;

[ApiController]
[Route("api/experiments")]
public sealed class ExperimentsController(IExperimentRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IReadOnlyList<Experiment>> List(CancellationToken token) =>
        await repository.ListAsync(token);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Experiment>> Get(int id, CancellationToken token)
    {
        var experiment = await repository.FindAsync(id, token);
        return experiment is null ? NotFound() : experiment;
    }

    [HttpPost]
    public async Task<ActionResult<Experiment>> Create(ExperimentSettings settings, CancellationToken token)
    {
        if (!settings.EpisodeFits)
            return InvalidEpisode();

        var experiment = new Experiment(settings);
        await repository.AddAsync(experiment, token);
        return CreatedAtAction(nameof(Get), new { id = experiment.Id }, experiment);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ExperimentSettings settings, CancellationToken token)
    {
        if (!settings.EpisodeFits)
            return InvalidEpisode();

        var experiment = await repository.FindAsync(id, token);
        if (experiment is null)
            return NotFound();

        experiment.Configure(settings);
        try
        {
            await repository.UpdateAsync(experiment, token);
            return NoContent();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken token)
    {
        var experiment = await repository.FindAsync(id, token);
        if (experiment is null)
            return NotFound();

        try
        {
            await repository.DeleteAsync(experiment, token);
            return NoContent();
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
    }

    [HttpGet("{id:int}/comparison")]
    public async Task<ActionResult<Comparison>> Compare(int id, CancellationToken token)
    {
        var experiment = await repository.FindAsync(id, token);
        return experiment is null ? NotFound() : Simulator.Compare(experiment);
    }

    private ActionResult InvalidEpisode()
    {
        ModelState.AddModelError(nameof(ExperimentSettings.EpisodeLength),
            "Эпизод должен целиком помещаться в длительность опыта.");
        return ValidationProblem(ModelState);
    }
}
