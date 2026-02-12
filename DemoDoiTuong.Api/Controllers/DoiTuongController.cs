using DemoDoiTuong.Api.Data.Entities;
using DemoDoiTuong.Api.Repositories;
using DemoDoiTuong.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DemoDoiTuong.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoiTuongController : ControllerBase
    {
        private readonly IDoiTuongRepository _repository;
        private readonly Services.IStorageService _storageService;

        public DoiTuongController(IDoiTuongRepository repository, Services.IStorageService storageService)
        {
            _repository = repository;
            _storageService = storageService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoiTuongDto>>> GetAll()
        {
            var items = await _repository.GetAllAsync();
            var dtos = items.Select(x => MapToDto(x));
            return Ok(dtos);
        }

        [HttpGet("paged")]
        public async Task<ActionResult<PagedResult<DoiTuongDto>>> GetPaged([FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 10)
        {
            var pagedResult = await _repository.GetPagedAsync(pageIndex, pageSize);
            
            var result = new PagedResult<DoiTuongDto>
            {
                Items = pagedResult.Items.Select(x => MapToDto(x)).ToList(),
                TotalCount = pagedResult.TotalCount,
                PageIndex = pagedResult.PageIndex,
                PageSize = pagedResult.PageSize
            };
            
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DoiTuongDto>> GetById(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(MapToDto(item));
        }

        [HttpPost]
        public async Task<ActionResult<DoiTuongDto>> Create([FromBody] CreateDoiTuongDto dto)
        {
            // Process Image upload if present
            string? imageUrl = await _storageService.UploadBase64ImageAsync("files", dto.LinkAnhDaiDienMinio);

            var entity = new DoiTuong
            {
                TenDoiTuong = dto.TenDoiTuong,
                Nhan = dto.Nhan,
                MoTa = dto.MoTa,
                MauNhan = dto.MauNhan,
                LinkAnhDaiDienMinio = imageUrl ?? dto.LinkAnhDaiDienMinio
            };

            var created = await _repository.CreateAsync(entity);
            return CreatedAtAction(nameof(GetById), new { id = created.IdDoiTuong }, MapToDto(created));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DoiTuongDto>> Update(int id, [FromBody] UpdateDoiTuongDto dto)
        {
            // Process Image upload if present
            string? imageUrl = await _storageService.UploadBase64ImageAsync("files", dto.LinkAnhDaiDienMinio);

            var entity = new DoiTuong
            {
                TenDoiTuong = dto.TenDoiTuong,
                Nhan = dto.Nhan,
                MoTa = dto.MoTa,
                MauNhan = dto.MauNhan,
                // Keep old url if no new one provided, or use new one if uploaded
                LinkAnhDaiDienMinio = imageUrl ?? dto.LinkAnhDaiDienMinio
            };

            var updated = await _repository.UpdateAsync(id, entity);
            if (updated == null) return NotFound();
            return Ok(MapToDto(updated));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        private static DoiTuongDto MapToDto(DoiTuong entity)
        {
            return new DoiTuongDto
            {
                IdDoiTuong = entity.IdDoiTuong,
                TenDoiTuong = entity.TenDoiTuong,
                Nhan = entity.Nhan,
                MoTa = entity.MoTa,
                MauNhan = entity.MauNhan,
                LinkAnhDaiDienMinio = entity.LinkAnhDaiDienMinio
            };
        }
    }
}
