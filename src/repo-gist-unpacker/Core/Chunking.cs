using System.Text;

namespace RepoGistUnpacker.Core;

public static class Chunking
{
  public static byte[] DecodeFromBase64Parts(IReadOnlyList<byte[]> base64PartBytes)
  {
    var combined = Combine(base64PartBytes);
    var b64 = Encoding.UTF8.GetString(combined);
    return Convert.FromBase64String(b64);
  }

  private static byte[] Combine(IReadOnlyList<byte[]> parts)
  {
    long total = 0;
    foreach (var p in parts) total += p.LongLength;
    if (total > int.MaxValue)
      throw new InvalidOperationException("Combined parts too large for in-memory reconstruction.");

    var buf = new byte[(int)total];
    var offset = 0;
    foreach (var p in parts)
    {
      Buffer.BlockCopy(p, 0, buf, offset, p.Length);
      offset += p.Length;
    }

    return buf;
  }
}
