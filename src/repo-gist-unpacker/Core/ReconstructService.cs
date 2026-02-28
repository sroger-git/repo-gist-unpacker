using System.Diagnostics;

namespace RepoGistUnpacker.Core;

public static class ReconstructService
{
  public static async Task ReconstructFromGistAsync(string gistIdOrUrl, string targetDir, bool overwrite, CancellationToken ct)
  {
    var gistId = ExtractGistId(gistIdOrUrl);
    var temp = Path.Combine(Path.GetTempPath(), $"repo-gist-unpacker-{Guid.NewGuid():N}");
    Directory.CreateDirectory(temp);

    try
    {
      var gistGitUrl = $"https://gist.github.com/{gistId}.git";
      await RunProcessAsync("git", ["clone", gistGitUrl, temp], Directory.GetCurrentDirectory(), ct);
      await UnpackService.UnpackAsync(new UnpackRequest(temp, targetDir, overwrite), ct);
    }
    finally
    {
      try { Directory.Delete(temp, recursive: true); } catch { }
    }
  }

  private static string ExtractGistId(string gistIdOrUrl)
  {
    var raw = gistIdOrUrl.Trim();
    if (string.IsNullOrWhiteSpace(raw))
      throw new InvalidOperationException("--gist must not be empty");

    if (!raw.StartsWith("http", StringComparison.OrdinalIgnoreCase))
      return raw.EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? raw[..^4] : raw;

    var uri = new Uri(raw);
    var last = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
    if (string.IsNullOrWhiteSpace(last))
      throw new InvalidOperationException($"Unable to parse gist ID from: {gistIdOrUrl}");
    return last.EndsWith(".git", StringComparison.OrdinalIgnoreCase) ? last[..^4] : last;
  }

  private static async Task RunProcessAsync(string fileName, IReadOnlyList<string> args, string workingDir, CancellationToken ct)
  {
    var psi = new ProcessStartInfo
    {
      FileName = fileName,
      WorkingDirectory = workingDir,
      RedirectStandardOutput = true,
      RedirectStandardError = true,
      UseShellExecute = false
    };

    foreach (var arg in args) psi.ArgumentList.Add(arg);

    using var proc = Process.Start(psi) ?? throw new InvalidOperationException($"Failed to start process: {fileName}");
    var stdout = proc.StandardOutput.ReadToEndAsync();
    var stderr = proc.StandardError.ReadToEndAsync();

    await proc.WaitForExitAsync(ct);
    if (proc.ExitCode != 0)
      throw new InvalidOperationException($"{fileName} {string.Join(' ', args)} failed ({proc.ExitCode}): {await stderr}");

    _ = await stdout;
  }
}
