using DairyFarm.Application.DTOs.MilkCollections;
using DairyFarm.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Interfaces.Repositories;

public interface IMilkCollectionRepository
{
    Task<MilkCollectionCreationResult> CreateAsync(int collectorAppUserId, CreateMilkCollectionRequest request, CancellationToken cancellationToken = default);

}
