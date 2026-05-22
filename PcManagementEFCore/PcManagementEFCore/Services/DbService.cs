using Microsoft.EntityFrameworkCore;
using PcManagementEFCore.Data;
using PcManagementEFCore.DTOs;
using PcManagementEFCore.Entities;

namespace PcManagementEFCore.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _context;

    public DbService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcResponseDto>> GetAllAsync()
    {
        return await _context.Pcs
            .AsNoTracking()
            .OrderBy(pc => pc.Id)
            .Select(pc => new PcResponseDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<PcComponentsResponseDto?> GetWithComponentsAsync(int id)
    {
        var pc = await _context.Pcs
            .AsNoTracking()
            .Include(pc => pc.PcComponents)
            .ThenInclude(pcComponent => pcComponent.Component)
            .ThenInclude(component => component.ComponentManufacturer)
            .Include(pc => pc.PcComponents)
            .ThenInclude(pcComponent => pcComponent.Component)
            .ThenInclude(component => component.ComponentType)
            .FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null) return null;

        return new PcComponentsResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents
                .OrderBy(pcComponent => pcComponent.ComponentCode)
                .Select(pcComponent => new PcComponentResponseDto
                {
                    Amount = pcComponent.Amount,
                    Component = new ComponentResponseDto
                    {
                        Code = pcComponent.Component.Code.Trim(),
                        Name = pcComponent.Component.Name,
                        Description = pcComponent.Component.Description,
                        Manufacturer = new ComponentManufacturerResponseDto
                        {
                            Id = pcComponent.Component.ComponentManufacturer.Id,
                            Abbreviation = pcComponent.Component.ComponentManufacturer.Abbreviation,
                            FullName = pcComponent.Component.ComponentManufacturer.FullName,
                            FoundationDate = pcComponent.Component.ComponentManufacturer.FoundationDate
                        },
                        Type = new ComponentTypeResponseDto
                        {
                            Id = pcComponent.Component.ComponentType.Id,
                            Abbreviation = pcComponent.Component.ComponentType.Abbreviation,
                            Name = pcComponent.Component.ComponentType.Name
                        }
                    }
                })
                .ToList()
        };
    }

    public async Task<PcResponseDto> CreateAsync(PcRequestDto request)
    {
        var pc = new Pc
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt!.Value,
            Stock = request.Stock
        };

        _context.Pcs.Add(pc);
        await _context.SaveChangesAsync();

        return MapToResponseDto(pc);
    }

    public async Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto request)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null) return null;

        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt!.Value;
        pc.Stock = request.Stock;

        await _context.SaveChangesAsync();

        return MapToResponseDto(pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.Pcs
            .Include(pc => pc.PcComponents)
            .FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null) return false;

        _context.Pcs.Remove(pc);
        await _context.SaveChangesAsync();

        return true;
    }

    private static PcResponseDto MapToResponseDto(Pc pc)
    {
        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }
}