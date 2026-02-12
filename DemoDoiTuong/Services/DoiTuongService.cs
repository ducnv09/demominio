using DemoDoiTuong.Shared.DTOs;
using System.Net.Http.Json;

namespace DemoDoiTuong.Services
{
    public interface IDoiTuongService
    {
        Task<List<DoiTuongDto>> GetAllAsync();
        Task<PagedResult<DoiTuongDto>?> GetPagedAsync(int pageIndex, int pageSize);
        Task<DoiTuongDto?> GetByIdAsync(int id);
        Task<DoiTuongDto?> CreateAsync(CreateDoiTuongDto dto);
        Task<DoiTuongDto?> UpdateAsync(int id, UpdateDoiTuongDto dto);
        Task<bool> DeleteAsync(int id);
    }

    public class DoiTuongService : IDoiTuongService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "api/DoiTuong";

        public DoiTuongService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<DoiTuongDto>> GetAllAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<DoiTuongDto>>(ApiUrl);
            return result ?? new List<DoiTuongDto>();
        }

        public async Task<PagedResult<DoiTuongDto>?> GetPagedAsync(int pageIndex, int pageSize)
        {
            var result = await _httpClient.GetFromJsonAsync<PagedResult<DoiTuongDto>>($"{ApiUrl}/paged?pageIndex={pageIndex}&pageSize={pageSize}");
            return result;
        }

        public async Task<DoiTuongDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<DoiTuongDto>($"{ApiUrl}/{id}");
        }

        public async Task<DoiTuongDto?> CreateAsync(CreateDoiTuongDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync(ApiUrl, dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<DoiTuongDto>();
            }
            return null;
        }

        public async Task<DoiTuongDto?> UpdateAsync(int id, UpdateDoiTuongDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"{ApiUrl}/{id}", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<DoiTuongDto>();
            }
            return null;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
