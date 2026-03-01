using HolidAI.Services.Identity.Application.Dto;
using HolidAI.Services.Identity.Application.Ports;
using HolidAI.Services.Identity.Domain.Common.Enums;
using HolidAI.Services.Identity.Domain.Common.ValueObjects;
using HolidAI.Services.Identity.Domain.Entities;
using MediatR;

namespace HolidAI.Services.Identity.Application.Users.Commands;

public class UpdateUser
{
    public record Command(long Id, string Username, string Email, string Password, UserRole Role,
        AddressDto Address) : IRequest<Response>;

    public record Response(long Id);

    public class Handler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            var (hash, salt) = passwordHasher.Hash(request.Password);
            var address = new Address(request.Address.Country, request.Address.City, request.Address.Street,
                request.Address.PostalCode);

            var user = new User(request.Username, request.Email, hash, salt, request.Role, address);
            user.Id = request.Id;
            
            await userRepository.UpdateAsync(user, cancellationToken);
            
            return new Response(request.Id);
        }
    }
}
