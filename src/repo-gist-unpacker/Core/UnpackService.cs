namespace RepoGistUnpacker.Core;

public sealed record UnpackRequest(string BundleDir, string TargetDir, bool Overwrite);

public static class UnpackService
{
  public static async Task UnpackAsync(UnpackRequest req, CancellationToken ct)
  {
    var indexPath = Path.Combine(req.BundleDir, "BUNDLE_INDEX.json");
    var index = await JsonUtil.ReadRequiredAsync<BundleIndex>(indexPath, ct);
    ValidateIndex(index);

    var partBytes = new List<byte[]>();
    foreach (var part in index.Bundle.Parts)
    {
      ct.ThrowIfCancellationRequested();

      var fullPath = Path.Combine(req.BundleDir, part.Filename);
      if (!File.Exists(fullPath))
        throw new InvalidOperationException($"Missing bundle part: {part.Filename}");

      var bytes = await File.ReadAllBytesAsync(fullPath, ct);
      if (bytes.LongLength != part.Bytes)
        throw new InvalidOperationException($"Part size mismatch for {part.Filename}: expected {part.Bytes} actual {bytes.LongLength}");

      var partSha = CryptoUtil.Sha256Hex(bytes);
      if (!partSha.Equals(part.Sha256, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException($"SHA256 mismatch for {part.Filename}: expected {part.Sha256} actual {partSha}");

      partBytes.Add(bytes);
    }

    var archiveBytes = Chunking.DecodeFromBase64Parts(partBytes);
    var archiveSha = CryptoUtil.Sha256Hex(archiveBytes);
    if (!archiveSha.Equals(index.Bundle.ArchiveSha256, StringComparison.OrdinalIgnoreCase))
      throw new InvalidOperationException($"Archive SHA256 mismatch: expected {index.Bundle.ArchiveSha256} actual {archiveSha}");

    await ArchiveUtil.ExtractArchiveAsync(archiveBytes, index.Bundle.Format, req.TargetDir, req.Overwrite, ct);

    var extractedCount = Directory.EnumerateFiles(req.TargetDir, "*", SearchOption.AllDirectories).Count();
    if (extractedCount != index.Bundle.TotalFilesIncluded)
      throw new InvalidOperationException($"Extraction file count mismatch: expected {index.Bundle.TotalFilesIncluded} actual {extractedCount}");
  }

  public static void ValidateIndex(BundleIndex index)
  {
    if (index.Tool?.Name != "repo-gist-bundler")
      throw new InvalidOperationException("BUNDLE_INDEX.json: tool.name must be repo-gist-bundler");
    if (string.IsNullOrWhiteSpace(index.CreatedUtcIso))
      throw new InvalidOperationException("BUNDLE_INDEX.json: created_utc_iso is required");
    if (index.Source is null)
      throw new InvalidOperationException("BUNDLE_INDEX.json: source is required");
    if (index.OptionsApplied is null)
      throw new InvalidOperationException("BUNDLE_INDEX.json: options_applied is required");
    if (index.Bundle is null)
      throw new InvalidOperationException("BUNDLE_INDEX.json: bundle is required");
    if (!index.Bundle.Encoding.Equals("base64", StringComparison.OrdinalIgnoreCase))
      throw new InvalidOperationException("BUNDLE_INDEX.json: bundle.encoding must be base64");
    if (index.Bundle.Parts is null || index.Bundle.Parts.Count == 0)
      throw new InvalidOperationException("BUNDLE_INDEX.json: bundle.parts must be non-empty");
    if (string.IsNullOrWhiteSpace(index.Bundle.ArchiveSha256))
      throw new InvalidOperationException("BUNDLE_INDEX.json: bundle.archive_sha256 is required");

    foreach (var p in index.Bundle.Parts)
    {
      if (string.IsNullOrWhiteSpace(p.Filename))
        throw new InvalidOperationException("BUNDLE_INDEX.json: bundle.parts[].filename is required");
      if (string.IsNullOrWhiteSpace(p.Sha256))
        throw new InvalidOperationException("BUNDLE_INDEX.json: bundle.parts[].sha256 is required");
      if (p.Bytes <= 0)
        throw new InvalidOperationException("BUNDLE_INDEX.json: bundle.parts[].bytes must be > 0");
    }
  }
}
