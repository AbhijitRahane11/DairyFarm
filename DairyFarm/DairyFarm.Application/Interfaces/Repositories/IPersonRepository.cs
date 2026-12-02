using DairyFarm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Application.Interfaces.Repositories
{
    public interface IPersonRepository
    {
        Task<Person?> GetByIdAsync(int personId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Person>> GetPagedAsync(int skip, int take, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Person>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);

        Task<bool> MobileExistsAsync(string moblileNumber, int? excludePersonId = null, CancellationToken cancellationToken = default);

        Task<bool> EmailExistsAsync(string emailAddress, int? excludePersonId = null, CancellationToken cancellationToken = default);

        Task AddAsync(Person person, CancellationToken cancellationToken = default);

        Task<bool> UpdateAsync(Person person, CancellationToken cancellationToken = default);
    }
}
