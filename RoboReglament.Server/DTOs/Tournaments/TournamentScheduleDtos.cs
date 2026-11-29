
using RoboReglament.Server.Models;

namespace RoboReglament.Server.DTOs.Schedule;

public sealed class TournamentScheduleResponse
{
    public int TournamentId { get; set; }

    public List<ScheduleDisciplineResponse> Disciplines { get; set; }
        = new();
}

public sealed class ScheduleDisciplineResponse
{
    public int DisciplineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public CompetitionFormat Format { get; set; }

    public List<ScheduleMatchResponse> Matches { get; set; }
        = new();
}

public sealed class ScheduleMatchResponse
{
    public int MatchId { get; set; }
    public int Number { get; set; }
    public string? Name { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public MatchStatus Status { get; set; }

    public List<ScheduleSideResponse> Sides { get; set; }
        = new();
}

public sealed class ScheduleSideResponse
{
    public int Number { get; set; }
    public string? Name { get; set; }

    public List<ScheduleTeamResponse> Teams { get; set; }
        = new();
}

public sealed class ScheduleTeamResponse
{
    public int TeamId { get; set; }
    public string Name { get; set; } = string.Empty;
}
