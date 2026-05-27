using ComputerApi.DTOs;

namespace ComputerApi.Services;

public interface IPcService
{
    Task<IEnumerable<PcListItemDto>> GetAllAsync();
    Task<PcComponentsDto?> GetWithComponentsAsync(int id);
    Task<PcListItemDto> CreateAsync(PcCreateUpdateDto dto);
    Task<PcListItemDto?> UpdateAsync(int id, PcCreateUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
