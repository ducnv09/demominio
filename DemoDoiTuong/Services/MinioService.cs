using DemoDoiTuong.Shared.DTOs;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Forms;

namespace DemoDoiTuong.Services
{

    public class MinioService : IMinioService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "api/minio";

        public MinioService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<BucketDto>> GetBucketsAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<BucketDto>>($"{ApiUrl}/buckets");
            return result ?? new List<BucketDto>();
        }

        public async Task<List<FileDto>> GetFilesAsync(string bucketName)
        {
            var result = await _httpClient.GetFromJsonAsync<List<FileDto>>($"{ApiUrl}/buckets/{bucketName}/files");
            return result ?? new List<FileDto>();
        }

        public async Task CreateFolderAsync(string bucketName, string folderName)
        {
            var encodedFolderName = Uri.EscapeDataString(folderName);
            var response = await _httpClient.PostAsync($"{ApiUrl}/buckets/{bucketName}/folders?folderName={encodedFolderName}", null);
            response.EnsureSuccessStatusCode();
        }

        public async Task CreateBucketAsync(string bucketName)
        {
            var response = await _httpClient.PostAsync($"{ApiUrl}/buckets?bucketName={bucketName}", null);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteBucketAsync(string bucketName)
        {
            var response = await _httpClient.DeleteAsync($"{ApiUrl}/buckets/{bucketName}");
            response.EnsureSuccessStatusCode();
        }

        public async Task RenameBucketAsync(string oldBucketName, string newBucketName)
        {
            var response = await _httpClient.PutAsync($"{ApiUrl}/buckets/{oldBucketName}?newBucketName={newBucketName}", null);
            response.EnsureSuccessStatusCode();
        }

        public async Task UploadFileAsync(string bucketName, IBrowserFile file)
        {
            using var content = new MultipartFormDataContent();
            using var fileContent = new StreamContent(file.OpenReadStream(long.MaxValue)); // Allow large files
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
            content.Add(fileContent, "file", file.Name);

            var response = await _httpClient.PostAsync($"{ApiUrl}/buckets/{bucketName}/files", content);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteFileAsync(string bucketName, string fileName)
        {
            var encodedFileName = Uri.EscapeDataString(fileName);
            var response = await _httpClient.DeleteAsync($"{ApiUrl}/buckets/{bucketName}/files/{encodedFileName}");
            response.EnsureSuccessStatusCode();
        }

        public async Task RenameFileAsync(string bucketName, string oldFileName, string newFileName)
        {
            var encodedOldFileName = Uri.EscapeDataString(oldFileName);
            var encodedNewFileName = Uri.EscapeDataString(newFileName);
            var response = await _httpClient.PutAsync($"{ApiUrl}/buckets/{bucketName}/files/{encodedOldFileName}?newFileName={encodedNewFileName}", null);
            response.EnsureSuccessStatusCode();
        }

        public async Task<string> GetPresignedUrlAsync(string bucketName, string fileName)
        {
            var encodedFileName = Uri.EscapeDataString(fileName);
            var result = await _httpClient.GetFromJsonAsync<PresignedUrlDto>($"{ApiUrl}/buckets/{bucketName}/files/{encodedFileName}/presigned");
            return result?.Url ?? "";
        }

        public string GetPreviewUrl(string bucketName, string fileName)
        {
            var encodedFileName = Uri.EscapeDataString(fileName);
            var baseAddr = _httpClient.BaseAddress?.ToString().TrimEnd('/') ?? "";
            return $"{baseAddr}/{ApiUrl}/buckets/{bucketName}/files/{encodedFileName}/preview";
        }
    }

    public class PresignedUrlDto
    {
        public string Url { get; set; }
    }
}
