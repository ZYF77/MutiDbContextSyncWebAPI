using System;
using API.Data.Interfaces;
using API.Models.New.Basic;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class MaterialsController(IMaterialRepository materialRepository) : BaseAPIController
{
    [HttpGet("test")]
    public async Task<ActionResult> Test()
    {
        // 1. Sync Units
        var units = await materialRepository.GetUnitsLegacyAsync();
        var newUnits = new List<Basic_Unit>();
        var unitIdMap = new Dictionary<long, Guid>();

        foreach (var unit in units)
        {
            var newId = Guid.CreateVersion7();
            unitIdMap[unit.Id] = newId;

            newUnits.Add(new Basic_Unit
            {
                Id = newId,
                Code = unit.Code,
                Name = unit.Name,
                LegacyId = unit.Id,
                CreateDate = unit.CreateDate,
                LastUpdateDate = unit.LastUpdateDate
            });
        }
        await materialRepository.BatchAddUnitsNewAsync(newUnits);

        // 2. Sync MaterialTypes
        var types = await materialRepository.GetMaterialTypesLegacyAsync();
        var newTypes = new List<Basic_MaterialType>();
        var typeIdMap = new Dictionary<long, Guid>();

        foreach (var type in types)
        {
            var newId = Guid.CreateVersion7();
            typeIdMap[type.Id] = newId;

            newTypes.Add(new Basic_MaterialType
            {
                Id = newId,
                Code = type.Code,
                Name = type.Name,
                LegacyId = type.Id,
                CreateDate = type.CreateDate,
                LastUpdateDate = type.LastUpdateDate
            });
        }
        await materialRepository.BatchAddMaterialTypesNewAsync(newTypes);

        // 3. Sync Materials
        var materials = await materialRepository.GetMaterialsLegacyAsync();
        var newMaterials = new List<Basic_Material>();
        foreach (var material in materials)
        {
            // Try to find mapped IDs; if not found, you might want to log it or handle it. 
            // For now, checks are strict or we assume data integrity in legacy DB.
            if (!unitIdMap.TryGetValue(material.UnitId, out var unitGuid))
            {
                // Handle missing unit reference if necessary. 
                // Currently skipping or defaulting could be dangerous if FK is required.
                // Assuming legacy DB integrity for now.
                // If specific behavior is needed (e.g. default unit), add it here.
                continue; 
            }

            if (!typeIdMap.TryGetValue(material.MaterialTypeId, out var typeGuid))
            {
                continue;
            }

            newMaterials.Add(new Basic_Material
            {
                Id = Guid.CreateVersion7(),
                Code = material.Code,
                Name = material.Name,
                Specs = material.Specs,
                Model = material.Model,
                LegacyId = material.Id,
                CreateDate = material.CreateDate,
                LastUpdateDate = material.LastUpdateDate,
                UnitId = unitGuid,
                MaterialTypeId = typeGuid,
                MinPackage = material.MinPackage
            });
        }
        await materialRepository.BatchAddMaterialsNewAsync(newMaterials);

        return Ok(new { 
            UnitsSynced = newUnits.Count, 
            TypesSynced = newTypes.Count, 
            MaterialsSynced = newMaterials.Count 
        });
    }
}
