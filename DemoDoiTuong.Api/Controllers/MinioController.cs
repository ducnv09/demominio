using Microsoft.AspNetCore.Mvc;
using DemoDoiTuong.Api.Services;
using DemoDoiTuong.Shared.DTOs;

namespace DemoDoiTuong.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MinioController : ControllerBase
    {
        private readonly IStorageService _storageService;

        public MinioController(IStorageService storageService)
        {
            _storageService = storageService;
        }

        [HttpGet("buckets")]
        public async Task<ActionResult<List<BucketDto>>> GetBuckets()
        {
            var buckets = await _storageService.ListBucketsAsync();
            return Ok(buckets);
        }

        [HttpGet("buckets/{bucketName}/files")]
        public async Task<ActionResult<List<FileDto>>> GetFiles(string bucketName)
        {
            var files = await _storageService.ListFilesAsync(bucketName);
            return Ok(files);
        }

        [HttpGet("buckets/{bucketName}/files/{fileName}/download")]
        public async Task<IActionResult> DownloadFile(string bucketName, string fileName)
        {
            try
            {
                var (stream, contentType) = await _storageService.GetFileStreamAsync(bucketName, fileName);
                return File(stream, contentType ?? "application/octet-stream", fileName);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("buckets/{bucketName}/files/{fileName}/preview")]
        public async Task<IActionResult> PreviewFile(string bucketName, string fileName)
        {
            try
            {
                var (stream, contentType) = await _storageService.GetFileStreamAsync(bucketName, fileName);
                return File(stream, contentType ?? "application/octet-stream");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("buckets/{bucketName}/folders")]
        public async Task<IActionResult> CreateFolder(string bucketName, [FromQuery] string folderName)
        {
            if (string.IsNullOrWhiteSpace(folderName))
                return BadRequest("Folder name is required.");

            try
            {
                await _storageService.CreateFolderAsync(bucketName, folderName);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("buckets")]
        public async Task<IActionResult> CreateBucket([FromQuery] string bucketName)
        {
            if (string.IsNullOrWhiteSpace(bucketName))
                return BadRequest("Bucket name is required.");

            try
            {
                await _storageService.CreateBucketAsync(bucketName);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("buckets/{bucketName}")]
        public async Task<IActionResult> DeleteBucket(string bucketName)
        {
            try
            {
                await _storageService.DeleteBucketAsync(bucketName);
                return Ok();
            }
            catch (Exception ex)
            {
                // Likely bucket not empty or not found
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("buckets/{oldBucketName}")]
        public async Task<IActionResult> RenameBucket(string oldBucketName, [FromQuery] string newBucketName)
        {
            if (string.IsNullOrWhiteSpace(newBucketName))
                return BadRequest("New bucket name is required.");

            try
            {
                await _storageService.RenameBucketAsync(oldBucketName, newBucketName);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("buckets/{bucketName}/files")]
        public async Task<IActionResult> UploadFile(string bucketName, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty.");

            try
            {
                var url = await _storageService.UploadFileAsync(bucketName, file);
                return Ok(new { Url = url });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("buckets/{bucketName}/files/{fileName}")]
        public async Task<IActionResult> DeleteFile(string bucketName, string fileName)
        {
            try
            {
                await _storageService.DeleteFileAsync(bucketName, fileName);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("buckets/{bucketName}/files/{oldFileName}")]
        public async Task<IActionResult> RenameFile(string bucketName, string oldFileName, [FromQuery] string newFileName)
        {
            if (string.IsNullOrWhiteSpace(newFileName))
                return BadRequest("New file name is required.");

            try
            {
                await _storageService.RenameFileAsync(bucketName, oldFileName, newFileName);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("buckets/{bucketName}/files/{fileName}/presigned")]
        public async Task<IActionResult> GetPresignedUrl(string bucketName, string fileName)
        {
            try
            {
                var url = await _storageService.GetPresignedUrlAsync(bucketName, fileName);
                return Ok(new { Url = url });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
