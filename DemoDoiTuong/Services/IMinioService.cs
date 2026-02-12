using DemoDoiTuong.Shared.DTOs;
using Microsoft.AspNetCore.Components.Forms;

namespace DemoDoiTuong.Services
{
    public interface IMinioService
    {
        Task<List<BucketDto>> GetBucketsAsync();
        Task<List<FileDto>> GetFilesAsync(string bucketName);
        Task CreateBucketAsync(string bucketName);
        Task DeleteBucketAsync(string bucketName);
        Task RenameBucketAsync(string oldBucketName, string newBucketName);
        Task UploadFileAsync(string bucketName, IBrowserFile file);
        Task DeleteFileAsync(string bucketName, string fileName);
        Task RenameFileAsync(string bucketName, string oldFileName, string newFileName);
        Task<string> GetPresignedUrlAsync(string bucketName, string fileName);
        Task CreateFolderAsync(string bucketName, string folderName);
        string GetPreviewUrl(string bucketName, string fileName);
    }
}
