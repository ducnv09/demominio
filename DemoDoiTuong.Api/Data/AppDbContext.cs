using Microsoft.EntityFrameworkCore;
using DemoDoiTuong.Api.Data.Entities;

namespace DemoDoiTuong.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<DoiTuong> DoiTuongs { get; set; }

        //dùng Data Annotations thì ko cần cái này
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<DoiTuong>(entity =>
        //    {
        //        entity.HasKey(e => e.IdDoiTuong);
        //        entity.ToTable("doi_tuong");
        //    });
        //}
    }
}
