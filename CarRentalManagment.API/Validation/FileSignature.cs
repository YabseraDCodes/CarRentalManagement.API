namespace CarRentalManagement.API.Validation;

public static class FileSignature
{
    private static readonly Dictionary<string, byte[][]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = [new byte[] { 0xFF, 0xD8, 0xFF }],
        [".jpeg"] = [new byte[] { 0xFF, 0xD8, 0xFF }],
        [".png"] = [new byte[] { 0x89, 0x50, 0x4E, 0x47 }],
        [".webp"] = [new byte[] { 0x52, 0x49, 0x46, 0x46 }] // RIFF
    };

    public static bool IsValidHeader(byte[] header, int bytesRead, string extension)
    {
        if (!Signatures.TryGetValue(extension, out var validHeaders))
            return false;

        return validHeaders.Any(sig =>
            bytesRead >= sig.Length &&
            header.Take(sig.Length).SequenceEqual(sig));
    }
}
