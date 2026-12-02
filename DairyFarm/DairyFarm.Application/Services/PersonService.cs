using DairyFarm.Application.DTOs.People;
using DairyFarm.Application.Exceptions;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;
using DairyFarm.Domain.Entities;
using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;

namespace DairyFarm.Application.Services
{
    public class PersonService : IPersonService
    {

        private readonly IPersonRepository _personRepository;

        public PersonService(IPersonRepository personRepository)
        {
            _personRepository = personRepository;
        }

        public async Task<IReadOnlyList<PersonResponse>> GetPageAsync(int PageNumber, int PageSize, CancellationToken cancellationToken = default)
        {
            int skip = (PageNumber - 1) * PageSize;
            var people = await _personRepository.GetPagedAsync(skip, PageSize, cancellationToken);

            return people.Select(MapToResponse).ToList();

        }

        public async Task<PersonResponse?> GetByIdAsync(int personId, CancellationToken cancellationToken = default)
        {
            var person = await _personRepository.GetByIdAsync(personId, cancellationToken);
            return person == null ? null : MapToResponse(person);
        }

        public async Task<IReadOnlyList<PersonResponse>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            searchTerm = searchTerm.Trim();
            if (string.IsNullOrWhiteSpace(searchTerm))
                throw new ArgumentNullException("Search Term is required");

            var people = await _personRepository.SearchAsync(searchTerm, cancellationToken);

            return people.Select(MapToResponse).ToList();
        }

        public async Task<PersonResponse> CreateAsync(CreatePersonRequest request, CancellationToken cancellationToken = default)
        {
            string? mobile = NormalizeMobile(request.MobileNumber);
            string? email = NormalizeEmail(request.EmailAddress);

            ValidateContact(mobile, email);
            if (mobile != null && await _personRepository.MobileExistsAsync(mobile, null, cancellationToken))
            {
                throw new DuplicatePersonContactException("This mobile number is already registered.");
            }
            if (email != null && await _personRepository.EmailExistsAsync(email, null, cancellationToken))
            {
                throw new DuplicatePersonContactException("This email address is already registered.");
            }

            var person = new Person
            {
                FullName = request.FullName.Trim(),
                MobileNumber = mobile,
                EmailAddress = email,
                Address = NormalizeOptional(request.Address),
                ProfilePhotoUrl = NormalizeOptional(request.ProfilePhotoUrl),
                CreatedAtUtc = DateTime.UtcNow,
            };

            await _personRepository.AddAsync(person, cancellationToken);

            return MapToResponse(person);

        }




        public async Task<PersonResponse?> UpdateAsync(int personId, UpdatePersonRequest request, CancellationToken cancellationToken = default)
        {
            var person = await _personRepository.GetByIdAsync(personId, cancellationToken);

            if (person == null)
                return null;

            string? mobile = NormalizeMobile(request.MobileNumber);
            string? email = NormalizeEmail(request.EmailAddress);

            ValidateContact(mobile, email);

            if (mobile != null && await _personRepository.MobileExistsAsync(mobile, personId, cancellationToken))
            {
                throw new DuplicatePersonContactException("This mobile number belongs to another person.");
            }

            if (email != null && await _personRepository.EmailExistsAsync(email, personId, cancellationToken))
            {
                throw new DuplicatePersonContactException("This email address belong to another person.");
            }

            person.FullName = request.FullName.Trim();
            person.MobileNumber = mobile;
            person.EmailAddress = email;
            person.Address = NormalizeOptional(request.Address);
            person.ProfilePhotoUrl=NormalizeOptional(request.ProfilePhotoUrl);
            person.UpdatedAtUtc = DateTime.UtcNow;

            await _personRepository.UpdateAsync(person, cancellationToken);
            return MapToResponse(person);

        }

        private static void ValidateContact(string? mobile, string? email)
        {
            if (mobile == null && email == null)
            {
                throw new ArgumentException("At least one mobile number or email is required.");
            }
        }
        private static string? NormalizeMobile(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }


        private static string? NormalizeEmail(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static PersonResponse MapToResponse(Person person)
        {
            return new PersonResponse
            {
                PersonId = person.PersonId,
                FullName = person.FullName,
                MobileNumber = person.MobileNumber,
                EmailAddress = person.EmailAddress,
                Address = person.Address,
                ProfilePhotoUrl = person.ProfilePhotoUrl,
                IsMobileVerified = person.MobileVerifiedAtUtc.HasValue,
                IsEmailVerified = person.EmailVerifiedAtUtc.HasValue,
                CreatedAtUtc = person.CreatedAtUtc,
                UpdatedAtUtc = person.UpdatedAtUtc

            };
        }
    }
}
