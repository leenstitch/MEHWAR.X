namespace MEHWAR.Application.DTOs.Home;

public record ImageUploadInput(Stream Stream, string FileName, string ContentType, long Length);