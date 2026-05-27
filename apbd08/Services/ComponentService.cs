using System.Globalization;
using apbd08.DataContext;
using apbd08.DTOs;
using apbd08.Exceptions;
using apbd08.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd08.Services;

public class ComponentService : IComponentService
{
    private readonly AppDbContext _context;
    
    public ComponentService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<GetPcDto>> GetPCs()
    {
        return await _context.PCs
            .Select(pc => new GetPcDto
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
    public async Task<PcWithComponentsDto> GetPcWithComponents(int id)
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponents)
            .ThenInclude(pcc => pcc.Component)
            .ThenInclude(c => c.ComponentManufacturer)
            .Include(p => p.PCComponents)
            .ThenInclude(pcc => pcc.Component)
            .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
            throw new NotFoundException("PC not found");

        return new PcWithComponentsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(pcc => new ComponentsForPcDto
            {
                Amount = pcc.Amount,
                Component = new ComponentDto
                {
                    Code = pcc.Component.Code,
                    Name = pcc.Component.Name,
                    Description = pcc.Component.Description,
                    ComponentManufacturer = new ManufacturerDto
                    {
                        Id = pcc.Component.ComponentManufacturer.Id,
                        Abbreviation = pcc.Component.ComponentManufacturer.Abbreviation,
                        FullName = pcc.Component.ComponentManufacturer.FullName,
                        FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate
                    },
                    ComponentType = new TypeDto
                    {
                        Id = pcc.Component.ComponentType.Id,
                        Abbreviation = pcc.Component.ComponentType.Abbreviation,
                        Name = pcc.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }
    public async Task<GetPcDto> AddPc(PostOrPutPcDto pc)
    {
        var newPc = new PC
        {
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
        
        _context.PCs.Add(newPc);
        await _context.SaveChangesAsync();
        
        return new GetPcDto
        {
            Id = newPc.Id,
            Name = newPc.Name,
            Weight = newPc.Weight,
            Warranty = newPc.Warranty,
            CreatedAt = newPc.CreatedAt,
            Stock = newPc.Stock
        };
    }
    public async Task UpdatePc(int id, PostOrPutPcDto pc)
    {
        var pcToUpdate = await _context.PCs
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pcToUpdate is null)
        {
            throw new NotFoundException("PC not found");
        }

        pcToUpdate.Name = pc.Name;
        pcToUpdate.Weight = pc.Weight;
        pcToUpdate.Warranty = pc.Warranty;
        pcToUpdate.CreatedAt = pc.CreatedAt;
        pcToUpdate.Stock = pc.Stock;
        await _context.SaveChangesAsync();
    }
    
    public async Task DeletePc(int id)
    {
        var pc = await _context.PCs
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
        {
            throw new NotFoundException();
        }

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
    }
    
}