using System.Text.Json.Serialization;

namespace RepoGistUnpacker.Core;

public sealed record ToolInfo(
  [property: JsonPropertyName("name")] string Name,
  [property: JsonPropertyName("version")] string Version);

public sealed record SourceInfo(
  [property: JsonPropertyName("path")] string Path,
  [property: JsonPropertyName("repo_url")] string? RepoUrl,
  [property: JsonPropertyName("branch")] string? Branch,
  [property: JsonPropertyName("commit_sha")] string? CommitSha);

public sealed record OptionsApplied(
  [property: JsonPropertyName("include_globs")] IReadOnlyList<string> IncludeGlobs,
  [property: JsonPropertyName("exclude_globs")] IReadOnlyList<string> ExcludeGlobs,
  [property: JsonPropertyName("respect_gitignore")] bool RespectGitignore,
  [property: JsonPropertyName("redact_secrets")] bool RedactSecrets,
  [property: JsonPropertyName("format")] string Format,
  [property: JsonPropertyName("deterministic")] bool Deterministic,
  [property: JsonPropertyName("chunk_mb")] int ChunkMb,
  [property: JsonPropertyName("max_file_mb")] int MaxFileMb);

public sealed record ExcludedFile(
  [property: JsonPropertyName("path")] string Path,
  [property: JsonPropertyName("reason")] string Reason,
  [property: JsonPropertyName("category")] string Category);

public sealed record BundlePart(
  [property: JsonPropertyName("filename")] string Filename,
  [property: JsonPropertyName("bytes")] long Bytes,
  [property: JsonPropertyName("sha256")] string Sha256);

public sealed record BundleInfo(
  [property: JsonPropertyName("format")] string Format,
  [property: JsonPropertyName("encoding")] string Encoding,
  [property: JsonPropertyName("deterministic")] bool Deterministic,
  [property: JsonPropertyName("chunked")] bool Chunked,
  [property: JsonPropertyName("parts")] IReadOnlyList<BundlePart> Parts,
  [property: JsonPropertyName("archive_sha256")] string ArchiveSha256,
  [property: JsonPropertyName("total_files_included")] int TotalFilesIncluded,
  [property: JsonPropertyName("total_bytes_included")] long TotalBytesIncluded);

public sealed record VerifyExamples(
  [property: JsonPropertyName("bash")] string Bash,
  [property: JsonPropertyName("powershell")] string PowerShell);

public sealed record ReconstructionInfo(
  [property: JsonPropertyName("steps")] IReadOnlyList<string> Steps,
  [property: JsonPropertyName("verify_examples")] VerifyExamples VerifyExamples);

public sealed record BundleIndex(
  [property: JsonPropertyName("tool")] ToolInfo Tool,
  [property: JsonPropertyName("created_utc_iso")] string CreatedUtcIso,
  [property: JsonPropertyName("source")] SourceInfo Source,
  [property: JsonPropertyName("options_applied")] OptionsApplied OptionsApplied,
  [property: JsonPropertyName("excluded_files")] IReadOnlyList<ExcludedFile> ExcludedFiles,
  [property: JsonPropertyName("bundle")] BundleInfo Bundle,
  [property: JsonPropertyName("reconstruction")] ReconstructionInfo Reconstruction);
