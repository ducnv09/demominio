using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoDoiTuong.Api.Data.Entities
{
    [Table("doi_tuong")]
    public class DoiTuong
    {
        [Key]
        [Column("id_doi_tuong")]
        public int IdDoiTuong { get; set; }

        [Column("ten_doi_tuong")]
        [MaxLength(100)]
        public string? TenDoiTuong { get; set; }

        [Column("nhan")]
        [MaxLength(100)]
        public string? Nhan { get; set; }

        [Column("mo_ta")]
        public string? MoTa { get; set; }

        [Column("mau_nhan")]
        [MaxLength(100)]
        public string? MauNhan { get; set; }

        [Column("link_anh_dai_dien_minio")]
        [MaxLength(100)]
        public string? LinkAnhDaiDienMinio { get; set; }
    }
}
