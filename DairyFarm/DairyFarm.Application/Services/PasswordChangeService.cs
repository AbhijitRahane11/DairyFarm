
using DairyFarm.Application.DTOs.Authentication;
using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Repositories;
using DairyFarm.Application.Interfaces.Services;

namespace DairyFarm.Application.Services;

public class PasswordChangeService : IPasswordChangeService
{
    private readonly IPasswordChangeRepository _passwordChangeRepository;
    private readonly IPasswordHashService _passwordHashService;

    public PasswordChangeService(
        IPasswordChangeRepository passwordChangeRepository,
        IPasswordHashService passwordHashService)
    {
        _passwordChangeRepository = passwordChangeRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<PasswordChangeResult> ChangePasswordAsync(
        int appUserId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Step 1: Validate AppUserId.
        if (appUserId <= 0)
        {
            throw new ArgumentException("Valid AppUserId is required.");
        }

        // Step 2: Validate passwords.
        if (string.IsNullOrWhiteSpace(request.CurrentPassword) ||
            string.IsNullOrWhiteSpace(request.NewPassword) ||
            string.IsNullOrWhiteSpace(request.ConfirmNewPassword))
        {
            throw new ArgumentException("All password fields are required.");
        }

        if (request.NewPassword.Length < 12 ||
            request.NewPassword.Length > 128)
        {
            throw new ArgumentException(
                "New password must contain between 12 and 128 characters.");
        }

        if (request.NewPassword != request.ConfirmNewPassword)
        {
            throw new ArgumentException(
                "New password and confirm password do not match.");
        }

        // Step 3: Retrieve the existing user.
        var user = await _passwordChangeRepository
            .GetUserForPasswordChangeAsync(
                appUserId,
                cancellationToken);

        if (user == null)
        {
            return PasswordChangeResult.UserNotFound;
        }

        if (!user.IsActive)
        {
            return PasswordChangeResult.AccountInactive;
        }

        // Step 4: Verify the current password.
        var verificationResult = _passwordHashService.VerifyPassword(
            user.PasswordHash,
            request.CurrentPassword);

        if (verificationResult == PasswordVerificationStatus.Failed)
        {
            return PasswordChangeResult.CurrentPasswordIncorrect;
        }

        // Step 5: Prevent reusing the current password.
        var newPasswordVerification = _passwordHashService.VerifyPassword(
            user.PasswordHash,
            request.NewPassword);

        if (newPasswordVerification != PasswordVerificationStatus.Failed)
        {
            return PasswordChangeResult.NewPasswordMustBeDifferent;
        }

        // Step 6: Generate the new password hash.
        string newPasswordHash = _passwordHashService.HashPassword(
            request.NewPassword);

        // Step 7: Update the database.
        bool updated = await _passwordChangeRepository.UpdatePasswordAsync(
            appUserId,
            newPasswordHash,
            cancellationToken);

        if (!updated)
        {
            return PasswordChangeResult.UpdateFailed;
        }

        return PasswordChangeResult.Changed;
    }
}
