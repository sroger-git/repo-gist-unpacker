using RepoGistUnpacker.Core;

namespace RepoGistUnpacker;

public static class Program
{
  public static async Task<int> Main(string[] args)
  {
    try
    {
      if (args.Length == 0 || IsHelp(args[0]))
      {
        PrintHelp();
        return 0;
      }

      var command = args[0].ToLowerInvariant();
      var options = ParseOptions(args.Skip(1).ToArray());

      return command switch
      {
        "unpack" => await RunUnpackAsync(options),
        "reconstruct" => await RunReconstructAsync(options),
        _ => throw new InvalidOperationException($"Unknown command: {command}")
      };
    }
    catch (OperationCanceledException)
    {
      Console.Error.WriteLine("Operation canceled.");
      return 130;
    }
    catch (Exception ex)
    {
      Console.Error.WriteLine($"Error: {ex.Message}");
      return 1;
    }
  }

  private static bool IsHelp(string arg)
    => arg is "--help" or "-h" or "-?" or "help";

  private static async Task<int> RunUnpackAsync(IReadOnlyDictionary<string, string?> options)
  {
    var bundleDir = GetRequired(options, "--bundle-dir");
    var target = GetRequired(options, "--target");
    var overwrite = GetBool(options, "--overwrite", defaultValue: false);

    await UnpackService.UnpackAsync(new UnpackRequest(bundleDir, target, overwrite), CancellationToken.None);
    Console.WriteLine($"Reconstructed to: {target}");
    return 0;
  }

  private static async Task<int> RunReconstructAsync(IReadOnlyDictionary<string, string?> options)
  {
    var gist = GetRequired(options, "--gist");
    var target = GetRequired(options, "--target");
    var overwrite = GetBool(options, "--overwrite", defaultValue: false);

    await ReconstructService.ReconstructFromGistAsync(gist, target, overwrite, CancellationToken.None);
    Console.WriteLine($"Reconstructed to: {target}");
    return 0;
  }

  private static string GetRequired(IReadOnlyDictionary<string, string?> options, string key)
  {
    if (options.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
      return value;
    throw new InvalidOperationException($"Missing required option: {key}");
  }

  private static bool GetBool(IReadOnlyDictionary<string, string?> options, string key, bool defaultValue)
  {
    if (!options.TryGetValue(key, out var value))
      return defaultValue;
    if (string.IsNullOrWhiteSpace(value))
      return true;
    if (bool.TryParse(value, out var parsed))
      return parsed;
    throw new InvalidOperationException($"Invalid boolean value for {key}: {value}");
  }

  private static Dictionary<string, string?> ParseOptions(string[] args)
  {
    var map = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
    for (var i = 0; i < args.Length; i++)
    {
      var token = args[i];
      if (!token.StartsWith("--", StringComparison.Ordinal))
        throw new InvalidOperationException($"Unexpected argument: {token}");

      string? value = null;
      if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
      {
        value = args[i + 1];
        i++;
      }

      map[token] = value;
    }

    return map;
  }

  private static void PrintHelp()
  {
    Console.WriteLine("repo-gist-unpacker");
    Console.WriteLine();
    Console.WriteLine("Usage:");
    Console.WriteLine("  repo-gist-unpacker unpack --bundle-dir <path> --target <path> [--overwrite true|false]");
    Console.WriteLine("  repo-gist-unpacker reconstruct --gist <gist_id_or_url> --target <path> [--overwrite true|false]");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    Console.WriteLine("  repo-gist-unpacker unpack --bundle-dir ./bundle --target ./repo");
    Console.WriteLine("  repo-gist-unpacker reconstruct --gist abc123 --target ./repo");
  }
}
