using PcManagementEFCore.DTOs;

namespace PcManagementEFCore.Services;

public interface IDbService
{
    Task<List<PcResponseDto>> GetAllAsync();
    Task<PcComponentsResponseDto?> GetWithComponentsAsync(int id);
    Task<PcResponseDto> CreateAsync(PcRequestDto request);
    Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto request);
    Task<bool> DeleteAsync(int id);
}