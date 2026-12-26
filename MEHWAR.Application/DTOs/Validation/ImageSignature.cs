namespace MEHWAR.Application.Validation;

// Content-Type and file name are chosen by the client, so check the real bytes.
public static class ImageSignature
{
    // Returns ".jpg", ".png", ".webp" or null. Leaves the stream at its start.
    public static async Task<string?> DetectExtensionAsync(Stream stream, CancellationToken ct)
    {
        var h = new byte[12];
        var read = await stream.ReadAtLeastAsync(h, h.Length, false, ct);
        stream.Position = 0;
        if (read < h.Length) return null;

        if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";
        if (h.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return ".png";
        if (h.AsSpan(0, 4).SequenceEqual("RIFF"u8) && h.AsSpan(8, 4).SequenceEqual("WEBP"u8)) return ".webp";
        return null;
    }
}
