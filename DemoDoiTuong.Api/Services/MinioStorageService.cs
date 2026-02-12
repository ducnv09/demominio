using Minio;
using Minio.DataModel.Args;
using DemoDoiTuong.Shared.DTOs;


namespace DemoDoiTuong.Api.Services
{
    public class MinioStorageService : IStorageService
    {
        private readonly IMinioClient _minioClient;
        private readonly string _bucketName;

        public MinioStorageService(IConfiguration configuration)
        {
            var endpoint = configuration["Minio:Endpoint"];
            var accessKey = configuration["Minio:AccessKey"];
            var secretKey = configuration["Minio:SecretKey"];
            _bucketName = configuration["Minio:BucketName"] ?? "files";

            _minioClient = new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey)
                .Build();
        }

        public async Task<string> UploadFileAsync(string bucketName, string fileName, Stream stream, string contentType)
        {
            try
            {
                // Ensure bucket exists
                var beArgs = new BucketExistsArgs().WithBucket(bucketName);
                bool found = await _minioClient.BucketExistsAsync(beArgs);
                if (!found)
                {
                    var mbArgs = new MakeBucketArgs().WithBucket(bucketName);
                    await _minioClient.MakeBucketAsync(mbArgs);
                }

                // Upload file
                var putObjectArgs = new PutObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(fileName)
                    .WithStreamData(stream)
                    .WithObjectSize(stream.Length)
                    .WithContentType(contentType);

                await _minioClient.PutObjectAsync(putObjectArgs);

                // Return URL
                var protocol = "http"; 
                var externalEndpoint = "localhost:9000"; 
                return $"{protocol}://{externalEndpoint}/{bucketName}/{fileName}";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MinIO Upload Error: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteFileAsync(string bucketName, string fileName)
        {
            try
            {
                var removeArgs = new RemoveObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(fileName);
                await _minioClient.RemoveObjectAsync(removeArgs);
            }
             catch (Exception ex)
            {
                Console.WriteLine($"MinIO Delete File Error: {ex.Message}");
                throw;
            }
        }
        public async Task<List<BucketDto>> ListBucketsAsync()
        {
            var list = await _minioClient.ListBucketsAsync();
            return list.Buckets.Select(b => new BucketDto
            {
                Name = b.Name,
                CreationDate = !string.IsNullOrEmpty(b.CreationDate) ? DateTime.Parse(b.CreationDate) : DateTime.MinValue // MinIO returns string date
            }).ToList();
        }

        public async Task<List<FileDto>> ListFilesAsync(string bucketName)
        {
            var files = new List<FileDto>();
            try
            {
                var args = new ListObjectsArgs()
                    .WithBucket(bucketName)
                    .WithRecursive(true);

                await foreach (var item in _minioClient.ListObjectsEnumAsync(args))
                {
                    files.Add(new FileDto
                    {
                        Name = item.Key,
                        Size = (long)item.Size,
                        LastModified = item.LastModifiedDateTime,
                        // ContentType is not available in list response
                    });
                }

                return files;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MinIO List Files Error: {ex.Message}");
                // Return empty list or throw?
                return new List<FileDto>();
            }
        }

        public async Task<(Stream Stream, string ContentType)> GetFileStreamAsync(string bucketName, string fileName)
        {
            var memoryStream = new MemoryStream();
            try
            {
                // Get object stats to get content type
                var statArgs = new StatObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(fileName);
                var stat = await _minioClient.StatObjectAsync(statArgs);

                // Get object
                var args = new GetObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(fileName)
                    .WithCallbackStream((stream) =>
                    {
                        stream.CopyTo(memoryStream);
                    });
                
                await _minioClient.GetObjectAsync(args);
                memoryStream.Position = 0;
                
                return (memoryStream, stat.ContentType);
            }
            catch (Exception ex)
            {
                 Console.WriteLine($"MinIO Get File Error: {ex.Message}");
                 throw;
            }
        }

        public async Task CreateBucketAsync(string bucketName)
        {
             try
            {
                var mbArgs = new MakeBucketArgs().WithBucket(bucketName);
                await _minioClient.MakeBucketAsync(mbArgs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MinIO Create Bucket Error: {ex.Message}");
                throw;
            }
        }

        public async Task DeleteBucketAsync(string bucketName)
        {
            try
            {
                // Note: MinIO requires bucket to be empty before deleting. 
                // Users might expect "force delete", but for safety we usually start with normal delete.
                // If the user wants to delete non-empty buckets, we'd need to delete all objects first.
                // For now, let's just assume valid delete request or let error bubble up.
                
                var rbArgs = new RemoveBucketArgs().WithBucket(bucketName);
                await _minioClient.RemoveBucketAsync(rbArgs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MinIO Delete Bucket Error: {ex.Message}");
                throw;
            }
        }

        public async Task RenameBucketAsync(string oldBucketName, string newBucketName)
        {
             try
            {
                // 1. Create new bucket
                var mbArgs = new MakeBucketArgs().WithBucket(newBucketName);
                await _minioClient.MakeBucketAsync(mbArgs);

                // 2. List all objects in old bucket
                var listArgs = new ListObjectsArgs().WithBucket(oldBucketName).WithRecursive(true);
                var filesToMove = new List<string>();
                
                await foreach (var item in _minioClient.ListObjectsEnumAsync(listArgs))
                {
                    filesToMove.Add(item.Key);
                }

                // 3. Copy objects to new bucket
                foreach (var fileKey in filesToMove)
                {
                     var copySourceArgs = new CopySourceObjectArgs()
                        .WithBucket(oldBucketName)
                        .WithObject(fileKey);

                    var copyArgs = new CopyObjectArgs()
                        .WithBucket(newBucketName)
                        .WithObject(fileKey)
                        .WithCopyObjectSource(copySourceArgs);

                    await _minioClient.CopyObjectAsync(copyArgs);
                }

                // 4. Delete objects from old bucket
                foreach (var fileKey in filesToMove)
                {
                    var removeArgs = new RemoveObjectArgs()
                        .WithBucket(oldBucketName)
                        .WithObject(fileKey);
                    await _minioClient.RemoveObjectAsync(removeArgs);
                }

                // 5. Delete old bucket
                var removeBucketArgs = new RemoveBucketArgs().WithBucket(oldBucketName);
                await _minioClient.RemoveBucketAsync(removeBucketArgs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MinIO Rename Bucket Error: {ex.Message}");
                throw;
            }
        }

        public async Task RenameFileAsync(string bucketName, string oldFileName, string newFileName)
        {
            try
            {
                // 1. Copy object to new name
                var copySourceArgs = new CopySourceObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(oldFileName);

                var copyArgs = new CopyObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(newFileName)
                    .WithCopyObjectSource(copySourceArgs);

                await _minioClient.CopyObjectAsync(copyArgs);

                // 2. Delete old object
                var removeArgs = new RemoveObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(oldFileName);
                await _minioClient.RemoveObjectAsync(removeArgs);
            }
             catch (Exception ex)
            {
                Console.WriteLine($"MinIO Rename File Error: {ex.Message}");
                throw;
            }
        }

        public async Task<string> UploadFileAsync(string bucketName, IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty", nameof(file));

            using var stream = file.OpenReadStream();
            return await UploadFileAsync(bucketName, file.FileName, stream, file.ContentType);
        }

        public async Task<string?> UploadBase64ImageAsync(string bucketName, string? base64Image)
        {
            if (string.IsNullOrEmpty(base64Image) || !base64Image.StartsWith("data:image"))
            {
                return null;
            }

            try
            {
                 // Format: data:image/png;base64,.....
                var parts = base64Image.Split(',');
                var header = parts[0];
                var base64Data = parts[1];
                
                // Get extension from header
                var extension = header.Split(';')[0].Split('/')[1];
                var contentType = header.Split(';')[0].Split(':')[1];

                var bytes = Convert.FromBase64String(base64Data);
                var fileName = $"{Guid.NewGuid()}.{extension}";

                using (var stream = new MemoryStream(bytes))
                {
                    return await UploadFileAsync(bucketName, fileName, stream, contentType);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Image Processing Error: {ex.Message}");
                return null;
            }
        }

        public async Task CreateFolderAsync(string bucketName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(folderName))
                throw new ArgumentException("Folder name is required", nameof(folderName));

            // Ensure folder name ends with /
            if (!folderName.EndsWith("/")) folderName += "/";

            try
            {
                // Create an empty object with a trailing slash to represent a folder
                var putObjectArgs = new PutObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(folderName)
                    .WithStreamData(new MemoryStream(new byte[0]))
                    .WithObjectSize(0)
                    .WithContentType("application/x-directory");

                await _minioClient.PutObjectAsync(putObjectArgs);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MinIO Create Folder Error: {ex.Message}");
                throw;
            }
        }
        
        public async Task<string> GetPresignedUrlAsync(string bucketName, string fileName, int expiryInSeconds = 3600)
        {
            try
            {
               var args = new PresignedGetObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(fileName)
                    .WithExpiry(expiryInSeconds);

                return await _minioClient.PresignedGetObjectAsync(args);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MinIO GetPresignedUrl Error: {ex.Message}");
                throw;
            }
        }
    }
}
