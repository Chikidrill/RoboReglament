
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoboReglament.Server.Data;
using RoboReglament.Server.DTOs.Schedule;
using RoboReglament.Server.Models;

namespace RoboReglament.Server.Controllers;

[ApiController]
[Route("api/tournaments/{tournamentId:int}/schedule")]
public sealed class TournamentScheduleController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TournamentScheduleController(
        ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<TournamentScheduleResponse>> Get(
        int tournamentId,
        CancellationToken cancellationToken)
    {
        var tournament = await _db.Tournaments
            .AsNoTracking()
            .Include(x => x.Disciplines)
            .FirstOrDefaultAsync(
                x => x.Id == tournamentId,
                cancellationToken);

        if (tournament is null ||
            tournament.Status == TournamentStatus.Draft)
        {
            return NotFound(new
            {
                message = "Турнир не найден."
            });
        }

        var response = new TournamentScheduleResponse
        {
            TournamentId = tournament.Id,
            Disciplines = tournament.Disciplines
                .OrderBy(x => x.Name)
                .Select(x => new ScheduleDisciplineResponse
                {
                    DisciplineId = x.Id,
                    Name = x.Name,
                    Format = x.Format
                })
                .ToList()
        };

        var matches = await _db.Matches
            .AsNoTracking()
            .Where(x => x.TournamentId == tournamentId)
            .Include(x => x.MatchGroups)
                .ThenInclude(x => x.MatchTeams)
                    .ThenInclude(x => x.Team)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        var disciplines = response.Disciplines
            .ToDictionary(x => x.DisciplineId);

        foreach (var match in matches)
        {
            if (!disciplines.TryGetValue(
                match.DisciplineId,
                out var discipline))
            {
                continue;
            }

            discipline.Matches.Add(new ScheduleMatchResponse
            {
                MatchId = match.Id,
                Number = match.Number,
                Name = match.Name,
                ScheduledAt = match.ScheduledAt,
                Status = match.Status,

                Sides = match.MatchGroups
                    .OrderBy(x => x.Number)
                    .Select(side => new ScheduleSideResponse
                    {
                        Number = side.Number,
                        Name = side.Name,

                        Teams = side.MatchTeams
                            .OrderBy(x => x.Position)
                            .Select(x => new ScheduleTeamResponse
                            {
                                TeamId = x.TeamId,
                                Name = x.Team.Name
                            })
                            .ToList()
                    })
                    .ToList()
            });
        }

        foreach (var discipline in response.Disciplines)
        {
            discipline.Matches = discipline.Matches
                .OrderBy(x => x.ScheduledAt.HasValue ? 0 : 1)
                .ThenBy(x => x.ScheduledAt)
                .ThenBy(x => x.Number)
                .ToList();
        }

        return Ok(response);
    }
}
