using DairyFarm.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface IFarmerRepository
{
    Task<FarmerCreationResult> CreateOrAssignAsync(int personId, string shift, int collectorAppUserId, CancellationToken cancellationToken);
}
