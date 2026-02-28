using System.Text.Json;

namespace RepoGistUnpacker.Core;

public static class JsonUtil
{
  private static readonly JsonSerializerOptions Options = new()
  {
    PropertyNamingPolicy = null,
    PropertyNameCaseInsensitive = true,
    WriteIndented = true
  };

  public static async Task<T> ReadRequiredAsync<T>(string path, CancellationToken ct = default)
  {
    if (!File.Exists(path))
      throw new InvalidOperationException($"Required file not found: {path}");

    await using var fs = File.OpenRead(path);
    var value = await JsonSerializer.DeserializeAsync<T>(fs, Options, ct);
    if (value is null)
      throw new InvalidOperationException($"Invalid JSON in {path}");
    return value;
  }
}
