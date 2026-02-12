using DemoDoiTuong.Api.Data.Entities;
using DemoDoiTuong.Shared.DTOs;

namespace DemoDoiTuong.Api.Repositories
{
    public interface IDoiTuongRepository
    {
        Task<IEnumerable<DoiTuong>> GetAllAsync();
        Task<PagedResult<DoiTuong>> GetPagedAsync(int pageIndex, int pageSize);
        Task<DoiTuong?> GetByIdAsync(int id);
        Task<DoiTuong> CreateAsync(DoiTuong doiTuong);
        Task<DoiTuong?> UpdateAsync(int id, DoiTuong doiTuong);
        Task<bool> DeleteAsync(int id);
    }
}
