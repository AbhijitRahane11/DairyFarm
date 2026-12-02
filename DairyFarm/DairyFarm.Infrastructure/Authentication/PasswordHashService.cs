using DairyFarm.Application.Enums;
using DairyFarm.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DairyFarm.Infrastructure.Authentication;

public class PasswordHashService : IPasswordHashService
{
    private readonly PasswordHasher<object> _passwordHasher;

    public PasswordHashService()
    {
        _passwordHasher=new PasswordHasher<object>();
    }

    public string HashPassword(string password)
    {
        if(string.IsNullOrWhiteSpace(password) )
        {
            throw new ArgumentException("Password cannot be empty.",nameof(password));
        }

        return _passwordHasher.HashPassword(new object(), password);
    }

    public PasswordVerificationStatus VerifyPassword(string storedHash, string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(storedHash) || string.IsNullOrWhiteSpace(providedPassword))
        {
            return PasswordVerificationStatus.Failed;
        }

        var result= _passwordHasher.VerifyHashedPassword(new object(),storedHash, providedPassword);

        return result switch
        {
            PasswordVerificationResult.Success => PasswordVerificationStatus.Success,
            PasswordVerificationResult.SuccessRehashNeeded => PasswordVerificationStatus.SuccessRehashNeeded,
            _ => PasswordVerificationStatus.Failed
        };
    }
}
