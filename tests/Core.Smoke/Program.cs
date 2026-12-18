using MobileLauncher.Core;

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
