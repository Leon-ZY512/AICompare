using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace AICompare.Services
{
    public class CustomPasswordValidator : IPasswordValidator<ApplicationUser>
    {
        public async Task<IdentityResult> ValidateAsync(UserManager<ApplicationUser> manager, ApplicationUser user, string password)
        {
            var errors = new List<IdentityError>();
            
            
            // check if password contains username
            if (!string.IsNullOrEmpty(user.Email) && password.Contains(user.Email.Split('@')[0], StringComparison.OrdinalIgnoreCase))
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordContainsUsername",
                    Description = "Password cannot contain your username"
                });
            }
            
            // check common passwords
            var commonPasswords = new HashSet<string> { "password", "123456", "qwerty", "welcome", "admin" };
            if (commonPasswords.Contains(password.ToLower()))
            {
                errors.Add(new IdentityError
                {
                    Code = "CommonPassword",
                    Description = "The password you chose is too common"
                });
            }
            
            // check sequential characters
            bool hasSequential = false;
            for (int i = 0; i < password.Length - 2; i++)
            {
                if (char.IsLetterOrDigit(password[i]) && 
                    char.IsLetterOrDigit(password[i + 1]) && 
                    char.IsLetterOrDigit(password[i + 2]))
                {
                    if ((password[i + 1] == password[i] + 1 && password[i + 2] == password[i] + 2) ||
                        (password[i + 1] == password[i] - 1 && password[i + 2] == password[i] - 2))
                    {
                        hasSequential = true;
                        break;
                    }
                }
            }
            
            if (hasSequential)
            {
                errors.Add(new IdentityError
                {
                    Code = "SequentialCharacters",
                    Description = "Password cannot contain sequential characters (like 'abc' or '123')"
                });
            }

            return errors.Count > 0 ? IdentityResult.Failed(errors.ToArray()) : IdentityResult.Success;
        }
    }
} 