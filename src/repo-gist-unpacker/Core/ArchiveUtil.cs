using System.Formats.Tar;
using System.IO.Compression;

namespace RepoGistUnpacker.Core;

public static class ArchiveUtil
{
  public static async Task ExtractArchiveAsync(byte[] archiveBytes, string format, string targetDir, bool overwrite, CancellationToken ct)
  {
    Directory.CreateDirectory(targetDir);

    if (format.Equals("tar.gz", StringComparison.OrdinalIgnoreCase))
    {
      await using var ms = new MemoryStream(archiveBytes);
      await using var gzip = new GZipStream(ms, CompressionMode.Decompress);
      using var tr = new TarReader(gzip);

      TarEntry? entry;
      while ((entry = tr.GetNextEntry()) is not null)
      {
        ct.ThrowIfCancellationRequested();
        if (entry.EntryType != TarEntryType.RegularFile) continue;

        var path = GetSafeDestinationPath(targetDir, entry.Name);
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

        if (File.Exists(path) && !overwrite)
          throw new InvalidOperationException($"File exists and overwrite is false: {path}");

        await using var outStream = File.Create(path);
        if (entry.DataStream is null) continue;
        await entry.DataStream.CopyToAsync(outStream, ct);
      }

      return;
    }

    if (format.Equals("zip", StringComparison.OrdinalIgnoreCase))
    {
      using var ms = new MemoryStream(archiveBytes);
      using var zip = new ZipArchive(ms, ZipArchiveMode.Read);
      foreach (var entry in zip.Entries)
      {
        ct.ThrowIfCancellationRequested();
        if (string.IsNullOrEmpty(entry.Name) && entry.FullName.EndsWith("/", StringComparison.Ordinal)) continue;

        var path = GetSafeDestinationPath(targetDir, entry.FullName);
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

        if (File.Exists(path) && !overwrite)
          throw new InvalidOperationException($"File exists and overwrite is false: {path}");

        await using var entryStream = entry.Open();
        await using var outStream = File.Create(path);
        await entryStream.CopyToAsync(outStream, ct);
      }

      return;
    }

    throw new InvalidOperationException($"Unsupported archive format: {format}");
  }

  private static string GetSafeDestinationPath(string targetDir, string entryName)
  {
    var normalized = entryName.Replace('\\', '/');
    var combined = Path.GetFullPath(Path.Combine(targetDir, normalized.Replace('/', Path.DirectorySeparatorChar)));
    var root = Path.GetFullPath(targetDir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

    if (!combined.StartsWith(root, StringComparison.Ordinal))
      throw new InvalidOperationException($"Archive entry escapes target directory: {entryName}");

    return combined;
  }
}
