namespace DemoDoiTuong.Api.Services
{
    public interface IStorageService
    {
        Task<string> UploadFileAsync(string bucketName, string fileName, Stream stream, string contentType);
        Task<List<DemoDoiTuong.Shared.DTOs.BucketDto>> ListBucketsAsync();
        Task<List<DemoDoiTuong.Shared.DTOs.FileDto>> ListFilesAsync(string bucketName);
        Task<(Stream Stream, string ContentType)> GetFileStreamAsync(string bucketName, string fileName);
        Task CreateBucketAsync(string bucketName);
        Task DeleteBucketAsync(string bucketName);
        Task RenameBucketAsync(string oldBucketName, string newBucketName);
        Task DeleteFileAsync(string bucketName, string fileName);
        Task RenameFileAsync(string bucketName, string oldFileName, string newFileName);
        Task<string> GetPresignedUrlAsync(string bucketName, string fileName, int expiryInSeconds = 3600);
        
        // Convenience methods
        Task<string> UploadFileAsync(string bucketName, IFormFile file);
        Task<string?> UploadBase64ImageAsync(string bucketName, string? base64Image);
        Task CreateFolderAsync(string bucketName, string folderName);
    }
}
