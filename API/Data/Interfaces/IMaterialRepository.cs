using System;
using API.Models.Legacy;
using API.Models.New.Basic;

namespace API.Data.Interfaces;

public interface IMaterialRepository
{
    Task<IList<BasicMaterial>> GetMaterialsLegacyAsync();
    Task<IReadOnlyList<Basic_Material>> GetMaterialsNewAsync();
    Task AddMaterialsNewAsync(List<Basic_Material> materials);
    Task BatchAddMaterialsNewAsync(List<Basic_Material> materials);

    #region test

    Task <IList<BasicUnit>> GetUnitsLegacyAsync();
    Task <IReadOnlyList<Basic_Unit>> GetUnitsNewAsync();
    Task <IList<BasicMaterialType>> GetMaterialTypesLegacyAsync();
    Task <IReadOnlyList<Basic_MaterialType>> GetMaterialTypesNewAsync();

    Task BatchAddMaterialTypesNewAsync(List<Basic_MaterialType> materialTypes);
    Task BatchAddUnitsNewAsync(List<Basic_Unit> units);

    #endregion
    
}
