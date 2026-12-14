using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using MEHWAR.Application.Exceptions;
using MEHWAR.Application.Interfaces.Services;

namespace MEHWAR.Infrastructure.Services;

public class CloudinaryImageStorageService : IImageStorageService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryImageStorageService(Cloudinary cloudinary) => _cloudinary = cloudinary;

    public async Task<(string Url, string PublicId)> UploadAsync(
        Stream stream, string fileName, string folder, CancellationToken ct)
    {
        var result = await _cloudinary.UploadAsync(new ImageUploadParams
        {
            File = new FileDescription(fileName, stream),
            Folder = folder
        }, ct);

        if (result.Error != null)
            throw new HousingDraftException(502, "فشل رفع الصورة، حاول مرة ثانية");

        return (result.SecureUrl.ToString(), result.PublicId);
    }

    public async Task DeleteAsync(string publicId, CancellationToken ct)
        => await _cloudinary.DestroyAsync(new DeletionParams(publicId));
}