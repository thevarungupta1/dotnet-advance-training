using System.Buffers;
using System.Runtime.CompilerServices;

namespace PerformanceScalability.Api.Services;

/// <summary>
/// Base64 decode using ArrayPool - no per-request byte[] allocation.
/// Realistic for APIs that receive base64 image/document payloads.
/// </summary>
public static class Base64Decoder
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (bool Success, int DecodedLength) DecodeToRentedBuffer(string base64)
    {
        if (string.IsNullOrEmpty(base64)) return (false, 0);
        try
        {
            var maxLen = (base64.Length * 3 + 3) / 4;
            var buffer = ArrayPool<byte>.Shared.Rent(maxLen);
            try
            {
                if (!Convert.TryFromBase64Chars(base64.AsSpan(), buffer, out var bytesWritten))
                    return (false, 0);
                return (true, bytesWritten);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }
        catch
        {
            return (false, 0);
        }
    }
}
