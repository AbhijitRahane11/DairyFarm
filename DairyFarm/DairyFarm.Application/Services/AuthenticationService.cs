
using DairyFarm.Application.Configuration;
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.Extensions.Options;

namespace DairyFarm.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IAuthenticationRepository _authenticationRepository;
    private readonly IPasswordHashService _passwordHashService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly AuthenticationSettings _settings;

    public AuthenticationService(
        IAuthenticationRepository authenticationRepository,
        IPasswordHashService passwordHashService,
        IJwtTokenService jwtTokenService,
        IOptions<AuthenticationSettings> options)
    {
        _authenticationRepository = authenticationRepository;
        _passwordHashService = passwordHashService;
        _jwtTokenService = jwtTokenService;
        _settings = options.Value;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.LoginIdentifier) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ArgumentException("Login identifier and password are required.");
        }

        if (_settings.MaxFailedLoginAttempts <= 0 || _settings.LockoutDurationMinutes <= 0)
        {
            throw new InvalidOperationException("Authentication settings are invalid.");
        }

        // Step 1: Normalize login identifier
        string loginIdentifier = request.LoginIdentifier.Trim();

        if (loginIdentifier.Contains('@'))
        {
            loginIdentifier = loginIdentifier.ToLowerInvariant();
        }

        // Step 2: Find user from database
        var user = await _authenticationRepository.GetUserForLoginAsync(loginIdentifier, cancellationToken);

        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedAccessException("Invalid login identifier or password.");
        }

        // Step 3: Check account lockout
        DateTime now = DateTime.UtcNow;

        if (user.LockedUntilUtc.HasValue && user.LockedUntilUtc.Value > now)
        {
            throw new UnauthorizedAccessException("Account is temporarily locked. Please try again later.");
        }

        // Step 4: Verify password
        var verificationResult = _passwordHashService.VerifyPassword(user.PasswordHash, request.Password);

        if (verificationResult == PasswordVerificationStatus.Failed)
        {
            await _authenticationRepository.RecordFailedLoginAsync(
                user.AppUserId,
                _settings.MaxFailedLoginAttempts,
                now.AddMinutes(_settings.LockoutDurationMinutes),
                cancellationToken);

            throw new UnauthorizedAccessException("Invalid login identifier or password.");
        }

        // Step 5: Upgrade old password hash when required
        if (verificationResult == PasswordVerificationStatus.SuccessRehashNeeded)
        {
            string newPasswordHash = _passwordHashService.HashPassword(request.Password);

            bool hashUpdated =
                await _authenticationRepository.UpdatePasswordHashAsync(user.AppUserId, newPasswordHash, cancellationToken);

            if (!hashUpdated)
            {
                throw new InvalidOperationException("Unable to update password hash.");
            }
        }

        // Step 6: Record successful login
        bool loginRecorded = await _authenticationRepository.RecordSuccessfulLoginAsync(user.AppUserId, now, cancellationToken);

        if (!loginRecorded)
        {
            throw new InvalidOperationException("Unable to record successful login.");
        }

        // Step 7: Generate JWT access token
        var token = _jwtTokenService.GenerateAccessToken(user.AppUserId, user.PersonId, user.Roles, user.SecurityStamp, user.MustChangePassword);

        // Step 8: Return login response
        return new LoginResponse
        {
            AppUserId = user.AppUserId,
            PersonId = user.PersonId,
            FullName = user.FullName,
            Roles = user.Roles,
            MustChangePassword = user.MustChangePassword,
            Token = token
        };
    }
}
