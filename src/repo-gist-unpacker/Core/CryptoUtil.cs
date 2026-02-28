using System.Security.Cryptography;

namespace RepoGistUnpacker.Core;

public static class CryptoUtil
{
  public static string Sha256Hex(ReadOnlySpan<byte> data)
  {
    Span<byte> hash = stackalloc byte[32];
    SHA256.HashData(data, hash);
    return Convert.ToHexString(hash).ToLowerInvariant();
  }
}
