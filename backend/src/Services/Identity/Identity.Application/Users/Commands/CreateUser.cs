using FluentValidation;
using HolidAI.Services.Identity.Application.Dto;
using HolidAI.Services.Identity.Application.Interfaces;
using HolidAI.Services.Identity.Application.Validation;
using HolidAI.Services.Identity.Domain.Common.Enums;
using HolidAI.Services.Identity.Domain.Common.ValueObjects;
using MediatR;
using HolidAI.Services.Identity.Domain.Entities;

namespace HolidAI.Services.Identity.Application.Users.Commands;

public class CreateUser
{
    public record Command(string Username, string Email, string Password, UserRole Role,
        AddressDto Address) : IRequest<Response>;

    public record Response(long Id);

    public class Handler(IApplicationDbContext dataContext, IPasswordHasher passwordHasher)
        : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            var (hash, salt) = passwordHasher.Hash(request.Password);

            var address = new Address(request.Address.Country, request.Address.City,
                request.Address.Street, request.Address.PostalCode);

            var user = new User(request.Username, request.Email,
                hash, salt, request.Role, address);

            await dataContext.Users.AddAsync(user, cancellationToken);

            await dataContext.SaveChangesAsync(cancellationToken);

            return new Response(user.Id);
        }
    }

    public class FluentValidator : AbstractValidator<Command>
    {
        public FluentValidator(IApplicationDbContext dataContext)
        {
            RuleFor(c => c.Username).NotEmpty().MaximumLength(50);
            RuleFor(c => c.Email)
                .NotEmpty()
                .EmailAddress()
                .CheckEmailExists(dataContext);
            RuleFor(c => c.Password).NotEmpty().MinimumLength(8);
        }
    }
}
