using System;
using API.Data.Interfaces;
using API.Models.Legacy;
using API.Models.New.Basic;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Services;

public class MaterialRepository(NewAppDbContext newAppDbContext,LegacyDbContext legacyDbContext) : IMaterialRepository
{
    readonly int batchSize = 1000;
    public async Task AddMaterialsNewAsync(List<Basic_Material> materials)
    {
        await newAppDbContext.Materials.AddRangeAsync(materials);
        await newAppDbContext.SaveChangesAsync();
    }

    public async Task BatchAddMaterialsNewAsync(List<Basic_Material> materials)
    {
        foreach (var batch in materials.Chunk(batchSize))
        {
            await newAppDbContext.Materials.AddRangeAsync(batch);
            await newAppDbContext.SaveChangesAsync();
            //清理变更追踪器，释放内存，防止越跑越慢
            newAppDbContext.ChangeTracker.Clear();
        }
    }

    public async Task BatchAddMaterialTypesNewAsync(List<Basic_MaterialType> materialTypes)
    {
        foreach (var batch in materialTypes.Chunk(batchSize))
        {
            await newAppDbContext.MaterialTypes.AddRangeAsync(batch);
            await newAppDbContext.SaveChangesAsync();
            newAppDbContext.ChangeTracker.Clear();
        }
    }

    public async Task BatchAddUnitsNewAsync(List<Basic_Unit> units)
    {
        foreach (var batch in units.Chunk(batchSize))
        {
            await newAppDbContext.Units.AddRangeAsync(batch);
            await newAppDbContext.SaveChangesAsync();
            newAppDbContext.ChangeTracker.Clear();
        }
    }

    public async Task<IList<BasicMaterial>> GetMaterialsLegacyAsync()
    {
        return await legacyDbContext.BasicMaterials.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<IReadOnlyList<Basic_Material>> GetMaterialsNewAsync()
    {
        return await newAppDbContext.Materials.ToListAsync();
    }

    public async Task<IList<BasicMaterialType>> GetMaterialTypesLegacyAsync()
    {
        return await legacyDbContext.BasicMaterialTypes.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<IReadOnlyList<Basic_MaterialType>> GetMaterialTypesNewAsync()
    {
        return await newAppDbContext.MaterialTypes.ToListAsync();
    }

    public async Task<IList<BasicUnit>> GetUnitsLegacyAsync()
    {
        return await legacyDbContext.BasicUnits.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
    }

    public async Task<IReadOnlyList<Basic_Unit>> GetUnitsNewAsync()
    {
        return await newAppDbContext.Units.ToListAsync();
    }
}
