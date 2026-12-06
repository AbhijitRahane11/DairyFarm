using DairyFarm.Application.DTOs.Collectors;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Services
{
    public class CollectorService : ICollectorService
    {
        private readonly ICollectorRepository _collectorRepository;

        public CollectorService(ICollectorRepository collectorRepository)
        {
            _collectorRepository = collectorRepository;
        }

        public async Task<CollectorCreationResult> CreateAsync(CreateCollectorRequest request, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (request.PersonId <= 0)
            {
                throw new ArgumentException("Valid PersonId is required.");
            }
            return await _collectorRepository.CreateAsync(request.PersonId, cancellationToken);
        }
    }
}
