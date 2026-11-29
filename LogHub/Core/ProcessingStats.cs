namespace LogHub.Core;

/// <summary>
/// Итоги одного прогона конвейера: сколько строк прочитано, сколько доставлено, сколько отброшено.
/// </summary>
public sealed record ProcessingStats(int Read, int Written, int Skipped);
