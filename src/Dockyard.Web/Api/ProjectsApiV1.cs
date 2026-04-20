using Dockyard.Core.Projects;
using Dockyard.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Dockyard.Web.Api;

/// <summary>Öffentliche Schnittstelle v1, eingefroren seit 1.3.0 (ADR-0004). Konsumenten: Kontor, Controlling.</summary>
public static class ProjectsApiV1
{
    private static readonly Dictionary<string, ProjectStatus> s_statusByName = new(StringComparer.OrdinalIgnoreCase)
    {
        ["planned"] = ProjectStatus.Planned,
        ["active"] = ProjectStatus.Active,
        ["completed"] = ProjectStatus.Completed,
        ["cancelled"] = ProjectStatus.Cancelled,
    };

    public static IEndpointRouteBuilder MapProjectsApiV1(this IEndpointRouteBuilder endpoints)
    {
        var v1 = endpoints.MapGroup("/api/v1");
        v1.MapGet("/projects", GetProjectsAsync).WithName("GetProjectsV1");
        return endpoints;
    }

    internal static async Task<Results<Ok<ProjectDto[]>, ProblemHttpResult>> GetProjectsAsync(
        string? status,
        IDbContextFactory<DockyardDbContext> contextFactory,
        CancellationToken cancellationToken)
    {
        ProjectStatus? filter = null;
        if (!string.IsNullOrEmpty(status))
        {
            if (!s_statusByName.TryGetValue(status, out var parsed))
            {
                return TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Unknown status",
                    detail: $"Unknown status '{status}'. Allowed values: planned, active, completed, cancelled.");
            }

            filter = parsed;
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = context.Projects.AsNoTracking();
        if (filter is not null)
        {
            query = query.Where(p => p.Status == filter);
        }

        var projects = await query
            .OrderBy(p => p.Key)
            .Select(p => new
            {
                p.Key,
                p.Title,
                Customer = p.Ship!.Customer!.Name,
                Ship = p.Ship.Name,
                p.Status,
                p.PlannedStart,
                p.PlannedEnd,
                p.CompletedOn,
            })
            .ToListAsync(cancellationToken);

        var result = projects
            .Select(p => new ProjectDto(p.Key, p.Title, p.Customer, p.Ship, ToContractName(p.Status), p.PlannedStart, p.PlannedEnd, p.CompletedOn))
            .ToArray();

        return TypedResults.Ok(result);
    }

    private static string ToContractName(ProjectStatus status) => status switch
    {
        ProjectStatus.Planned => "planned",
        ProjectStatus.Active => "active",
        ProjectStatus.Completed => "completed",
        ProjectStatus.Cancelled => "cancelled",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };
}
