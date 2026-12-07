using DairyFarm.Application.DTOs.Farmers;
using DairyFarm.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface IFarmerRepository
{
    Task<FarmerCreationResult> CreateOrAssignAsync(int personId, string shift, int collectorAppUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<FarmerSearchResponse>> SearchAsync(string searchTerm, CancellationToken cancellationToken);


}
