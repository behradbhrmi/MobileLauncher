using System.Text.Json;
using System.Text.Json.Serialization;

namespace MobileLauncher.Core;

/// <summary>A portable, versioned snapshot of one launcher profile.</summary>
public sealed record LauncherProfileArchiveDocument(
    int FormatVersion,
    string ProfileId,
    string ProfileName,
    DateTimeOffset ExportedAtUtc,
    LauncherState State)
{
    public TaskbarConfiguration Taskbar { get; init; } = TaskbarConfiguration.CreateDefault();
}

public sealed record LauncherProfileImportResult(
    LauncherProfileArchiveDocument? Document,
    IReadOnlyList<string> Errors)
{
    public bool Success => Document is not null && Errors.Count == 0;
}

/// <summary>
/// Validates and serializes profile snapshots. File access and cloud sync deliberately
/// remain in platform adapters; this codec is deterministic and platform-neutral.
/// </summary>
public static class LauncherProfileArchiveCodec
{
    public const int CurrentFormatVersion = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
    };

    public static byte[] Export(
        LauncherState state,
        string profileId,
        string profileName,
        DateTimeOffset? exportedAtUtc = null,
        TaskbarConfiguration? taskbar = null)
    {
        ArgumentNullException.ThrowIfNull(state);
        var errors = LauncherStateValidator.Validate(state);
        if (errors.Count != 0)
            throw new ArgumentException("Launcher state is invalid: " + string.Join(" ", errors), nameof(state));
        if (string.IsNullOrWhiteSpace(profileId))
            throw new ArgumentException("A profile ID is required.", nameof(profileId));
        if (string.IsNullOrWhiteSpace(profileName))
            throw new ArgumentException("A profile name is required.", nameof(profileName));
        var selectedTaskbar = taskbar ?? TaskbarConfiguration.CreateDefault();
        var taskbarErrors = TaskbarConfiguration.Validate(selectedTaskbar);
        if (taskbarErrors.Count != 0)
            throw new ArgumentException("Taskbar configuration is invalid: " + string.Join(" ", taskbarErrors), nameof(taskbar));

        var document = new LauncherProfileArchiveDocument(
            CurrentFormatVersion,
            profileId.Trim(),
            profileName.Trim(),
            (exportedAtUtc ?? DateTimeOffset.UtcNow).ToUniversalTime(),
            state)
        {
            Taskbar = selectedTaskbar
        };
        return JsonSerializer.SerializeToUtf8Bytes(document, JsonOptions);
    }

    public static LauncherProfileImportResult Import(ReadOnlySpan<byte> archiveBytes)
    {
        if (archiveBytes.IsEmpty)
            return Failure("The profile archive is empty.");

        LauncherProfileArchiveDocument? document;
        try
        {
            document = JsonSerializer.Deserialize<LauncherProfileArchiveDocument>(archiveBytes, JsonOptions);
        }
        catch (JsonException)
        {
            return Failure("The profile archive is not valid JSON or does not match the expected format.");
        }
        catch (NotSupportedException)
        {
            return Failure("The profile archive contains unsupported data.");
        }

        if (document is null)
            return Failure("The profile archive contains no profile.");

        if (document.FormatVersion != CurrentFormatVersion)
            return Failure($"Unsupported profile archive version {document.FormatVersion}. This version supports {CurrentFormatVersion}.");

        if (string.IsNullOrWhiteSpace(document.ProfileId) || string.IsNullOrWhiteSpace(document.ProfileName))
            return Failure("The profile archive must include a profile ID and name.");

        if (document.State is null)
            return Failure("The profile archive does not contain launcher state.");

        var stateErrors = LauncherStateValidator.Validate(document.State);
        if (stateErrors.Count != 0)
            return new LauncherProfileImportResult(null, stateErrors);

        if (document.Taskbar is null)
            return Failure("The profile archive has no taskbar configuration.");
        var taskbarErrors = TaskbarConfiguration.Validate(document.Taskbar);
        if (taskbarErrors.Count != 0)
            return new LauncherProfileImportResult(null, taskbarErrors);

        return new LauncherProfileImportResult(document, Array.Empty<string>());
    }

    private static LauncherProfileImportResult Failure(string error) =>
        new(null, [error]);
}
