using DemoDoiTuong.Api.Data;
using DemoDoiTuong.Api.Data.Entities;
using DemoDoiTuong.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DemoDoiTuong.Api.Repositories
{
    public class DoiTuongRepository : IDoiTuongRepository
    {
        private readonly AppDbContext _context;

        public DoiTuongRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DoiTuong>> GetAllAsync()
        {
            return await _context.DoiTuongs.ToListAsync();
        }

        public async Task<PagedResult<DoiTuong>> GetPagedAsync(int pageIndex, int pageSize)
        {
            var query = _context.DoiTuongs.AsQueryable();
            var totalCount = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.IdDoiTuong)
                                   .Skip((pageIndex - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

            return new PagedResult<DoiTuong>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }

        public async Task<DoiTuong?> GetByIdAsync(int id)
        {
            return await _context.DoiTuongs.FindAsync(id);
        }

        public async Task<DoiTuong> CreateAsync(DoiTuong doiTuong)
        {
            _context.DoiTuongs.Add(doiTuong);
            await _context.SaveChangesAsync();
            return doiTuong;
        }

        public async Task<DoiTuong?> UpdateAsync(int id, DoiTuong doiTuong)
        {
            var existing = await _context.DoiTuongs.FindAsync(id);
            if (existing == null) return null;

            existing.TenDoiTuong = doiTuong.TenDoiTuong;
            existing.Nhan = doiTuong.Nhan;
            existing.MoTa = doiTuong.MoTa;
            existing.MauNhan = doiTuong.MauNhan;
            existing.LinkAnhDaiDienMinio = doiTuong.LinkAnhDaiDienMinio;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var doiTuong = await _context.DoiTuongs.FindAsync(id);
            if (doiTuong == null) return false;

            _context.DoiTuongs.Remove(doiTuong);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
