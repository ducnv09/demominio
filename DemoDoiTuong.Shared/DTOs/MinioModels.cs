using System;

namespace DemoDoiTuong.Shared.DTOs
{
    public class BucketDto
    {
        public string Name { get; set; }
        public DateTime CreationDate { get; set; }
    }

    public class FileDto
    {
        public string Name { get; set; }
        public long Size { get; set; }
        public DateTime? LastModified { get; set; }
        public string ContentType { get; set; }
    }
}
