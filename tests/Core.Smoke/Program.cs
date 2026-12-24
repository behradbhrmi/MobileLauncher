using MobileLauncher.Core;
using System.Text;

var state = LauncherDefaults.Create();
var errors = LauncherStateValidator.Validate(state);
if (errors.Count != 0)
    throw new InvalidOperationException(string.Join(Environment.NewLine, errors));

var tiles = state.Groups.SelectMany(group => group.Tiles).ToArray();
if (tiles.Length != 5)
    throw new InvalidOperationException($"Expected five sample tiles; got {tiles.Length}.");
if (tiles.Select(tile => tile.Id).Distinct(StringComparer.Ordinal).Count() != tiles.Length)
    throw new InvalidOperationException("Sample tile identities are not unique.");

var invalid = state with { Groups = state.Groups.Concat([state.Groups[0]]).ToArray() };
if (LauncherStateValidator.Validate(invalid).Count == 0)
    throw new InvalidOperationException("Duplicate group identity was not rejected.");

Console.WriteLine("Launcher Core smoke checks passed: schema, references, five sample tiles, unique identity and duplicate rejection.");


var archive = LauncherProfileArchiveCodec.Export(state, "default", "Default", DateTimeOffset.UnixEpoch);
var imported = LauncherProfileArchiveCodec.Import(archive);
if (!imported.Success || imported.Document is null)
    throw new InvalidOperationException("A valid profile archive did not round-trip: " + string.Join(" ", imported.Errors));
if (imported.Document.ProfileId != "default" || imported.Document.ProfileName != "Default")
    throw new InvalidOperationException("Profile metadata was not preserved.");
if (!imported.Document.State.Groups.Select(group => group.Id)
    .SequenceEqual(state.Groups.Select(group => group.Id), StringComparer.Ordinal))
    throw new InvalidOperationException("Profile group layout was not preserved.");

var futureArchive = Encoding.UTF8.GetString(archive)
    .Replace("\\"formatVersion\\": 1", "\\"formatVersion\\": 99", StringComparison.Ordinal);
var futureImport = LauncherProfileArchiveCodec.Import(Encoding.UTF8.GetBytes(futureArchive));
if (futureImport.Success || futureImport.Errors.Count == 0)
    throw new InvalidOperationException("A future profile archive version was not rejected safely.");

var corruptImport = LauncherProfileArchiveCodec.Import(Encoding.UTF8.GetBytes("{"));
if (corruptImport.Success || corruptImport.Errors.Count == 0)
    throw new InvalidOperationException("A corrupt profile archive was not rejected safely.");

Console.WriteLine("Profile archive smoke checks passed: round-trip, metadata, future-version rejection and corrupt-input recovery.");
