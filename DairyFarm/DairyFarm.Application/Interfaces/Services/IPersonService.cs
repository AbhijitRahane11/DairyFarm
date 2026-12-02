using DairyFarm.Application.DTOs.People;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Interfaces.Services;

public interface IPersonService
{
    Task<IReadOnlyList<PersonResponse>> GetPageAsync(int PageNumber, int PageSize, CancellationToken cancellationToken = default);

    Task<PersonResponse?> GetByIdAsync(int personId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PersonResponse>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);

    Task<PersonResponse> CreateAsync(CreatePersonRequest request, CancellationToken cancellationToken = default);

    Task<PersonResponse?> UpdateAsync(int personId, UpdatePersonRequest request, CancellationToken cancellationToken = default);

}
