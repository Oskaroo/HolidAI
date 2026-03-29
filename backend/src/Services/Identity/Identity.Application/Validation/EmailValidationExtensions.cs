using FluentValidation;
using HolidAI.Services.Identity.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Identity.Application.Validation;

public static class EmailValidationExtensions
{
    public static IRuleBuilderOptions<T, string> CheckEmailExists<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IApplicationDbContext dataContext)
    {
        return ruleBuilder
            .MustAsync(async (email, ct) =>
                !await dataContext.Users.AnyAsync(
                    u => u.Email.ToLower().Trim() == email.ToLower().Trim(),
                    ct))
            .WithMessage("Email already exists.");
    }
}
