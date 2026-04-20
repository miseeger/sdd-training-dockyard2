namespace Dockyard.Web.Api;

/// <summary>
/// Antwortelement von <c>GET /api/v1/projects</c>. Teil des eingefrorenen Vertrags v1
/// (docs/api/projects-v1.md, ADR-0004): Felder, Namen und Formate werden nicht geändert.
/// </summary>
public sealed record ProjectDto(
    string Key,
    string Title,
    string Customer,
    string Ship,
    string Status,
    DateOnly PlannedStart,
    DateOnly PlannedEnd,
    DateOnly? CompletedOn);
