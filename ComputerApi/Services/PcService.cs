using ComputerApi.Data;
using ComputerApi.DTOs;
using ComputerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerApi.Services;

public class PcService(AppDbContext db) : IPcService
{
    public async Task<IEnumerable<PcListItemDto>> GetAllAsync()
    {
        return await db.PCs
            .Select(p => new PcListItemDto(p.Id, p.Name, p.Weight, p.Warranty, p.CreatedAt, p.Stock))
            .ToListAsync();
    }

    public async Task<PcComponentsDto?> GetWithComponentsAsync(int id)
    {
        var pc = await db.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Manufacturer)
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null) return null;

        return new PcComponentsDto(
            pc.Id,
            pc.Name,
            pc.Weight,
            pc.Warranty,
            pc.CreatedAt,
            pc.Stock,
            pc.PCComponents.Select(pcComp => new PcComponentItemDto(
                pcComp.Amount,
                new ComponentDetailDto(
                    pcComp.Component.Code,
                    pcComp.Component.Name,
                    pcComp.Component.Description,
                    new ManufacturerDto(
                        pcComp.Component.Manufacturer.Id,
                        pcComp.Component.Manufacturer.Abbreviation,
                        pcComp.Component.Manufacturer.FullName,
                        pcComp.Component.Manufacturer.FoundationDate
                    ),
                    new ComponentTypeDto(
                        pcComp.Component.ComponentType.Id,
                        pcComp.Component.ComponentType.Abbreviation,
                        pcComp.Component.ComponentType.Name
                    )
                )
            ))
        );
    }

    public async Task<PcListItemDto> CreateAsync(PcCreateUpdateDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        db.PCs.Add(pc);
        await db.SaveChangesAsync();

        return new PcListItemDto(pc.Id, pc.Name, pc.Weight, pc.Warranty, pc.CreatedAt, pc.Stock);
    }

    public async Task<PcListItemDto?> UpdateAsync(int id, PcCreateUpdateDto dto)
    {
        var pc = await db.PCs.FindAsync(id);
        if (pc is null) return null;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await db.SaveChangesAsync();

        return new PcListItemDto(pc.Id, pc.Name, pc.Weight, pc.Warranty, pc.CreatedAt, pc.Stock);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await db.PCs.FindAsync(id);
        if (pc is null) return false;

        db.PCs.Remove(pc);
        await db.SaveChangesAsync();
        return true;
    }
}
