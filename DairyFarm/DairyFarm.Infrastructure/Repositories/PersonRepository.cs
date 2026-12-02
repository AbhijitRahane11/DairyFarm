
using DairyFarm.Domain.Entities;
using DairyFarm.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

using DomainPerson = DairyFarm.Domain.Entities.Person;
using PersonEntity = DairyFarm.Infrastructure.Entities.Person;

using DairyFarm.Application.Interfaces.Repositories;
namespace DairyFarm.Infrastructure.Repositories;

public class PersonRepository : IPersonRepository
{

    private readonly DairyFarmDbContext _context;
    public PersonRepository(DairyFarmDbContext context)
    {
        _context = context;
    }

    public async Task<DomainPerson?> GetByIdAsync(int personId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.People.AsNoTracking().FirstOrDefaultAsync(p => p.PersonId == personId, cancellationToken);
        return entity == null ? null : MapToDomain(entity);
    }

    public async Task<IReadOnlyList<DomainPerson>> GetPagedAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        var entities = await _context.People.AsNoTracking().OrderBy(p => p.PersonId).Skip(skip).Take(take).ToListAsync(cancellationToken);
        return entities.Select(MapToDomain).ToList();
    }
    public async Task<IReadOnlyList<DomainPerson>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {

        var entities = await _context.People.AsNoTracking()
            .Where(p => p.FullName.Contains(searchTerm) ||
                      (p.MobileNumber != null && p.MobileNumber.Contains(searchTerm)) ||
                      (p.EmailAddress != null && p.EmailAddress.Contains(searchTerm)))
            .OrderBy(p => p.FullName).Take(25).ToListAsync(cancellationToken);

        return entities.Select(MapToDomain).ToList();
    }

    public async Task<bool> MobileExistsAsync(string moblileNumber, int? excludePersonId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.People.AsNoTracking().Where(p => p.MobileNumber == moblileNumber);
        if (excludePersonId.HasValue)
        {
            query = query.Where(p => p.PersonId != excludePersonId.Value);
        }
        return await query.AnyAsync(cancellationToken);
    }

    public Task<bool> EmailExistsAsync(string emailAddress, int? excludePersonId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.People.AsNoTracking().Where(p => p.EmailAddress == emailAddress);
        if (excludePersonId.HasValue)
        {
            query = query.Where(p => p.PersonId == excludePersonId.Value);
        }
        return query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(DomainPerson person, CancellationToken cancellationToken = default)
    {
        var entity = new PersonEntity()
        {
            FullName = person.FullName,
            MobileNumber = person.MobileNumber,
            EmailAddress = person.EmailAddress,
            Address = person.Address,
            ProfilePhotoUrl = person.ProfilePhotoUrl,
            CreatedAtUtc = person.CreatedAtUtc,
        };

        await _context.People.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync();
        person.PersonId = entity.PersonId;
    }





    public async Task<bool> UpdateAsync(DomainPerson person, CancellationToken cancellationToken = default)
    {
        var entity = await _context.People.FirstOrDefaultAsync(p => p.PersonId == person.PersonId, cancellationToken);

        if (entity == null)
            return false;

        entity.FullName = person.FullName;
        entity.MobileNumber = person.MobileNumber;
        entity.EmailAddress = person.EmailAddress;
        entity.Address = person.Address;
        entity.ProfilePhotoUrl = person.ProfilePhotoUrl;
        entity.UpdatedAtUtc = person.UpdatedAtUtc;


        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public static DomainPerson MapToDomain(PersonEntity entity)
    {
        return new DomainPerson
        {
            PersonId = entity.PersonId,
            FullName = entity.FullName,
            MobileNumber = entity.MobileNumber,
            EmailAddress = entity.EmailAddress,
            MobileVerifiedAtUtc = entity.MobileVerifiedAtUtc,
            EmailVerifiedAtUtc = entity.EmailVerifiedAtUtc,
            Address = entity.Address,
            ProfilePhotoUrl = entity.ProfilePhotoUrl,
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc
        };
    }
}

