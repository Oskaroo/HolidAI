using HolidAI.Services.Identity.Application.Dto;
using HolidAI.Services.Identity.Application.Ports;
using HolidAI.Services.Identity.Domain.Entities;
using MediatR;

namespace HolidAI.Services.Identity.Application.Users.Queries;

public class GetUsers
{
    public record Query(long? Id = null, string? Email = null, int Skip = 0, int Take = 50) : IRequest<Response>;

    public record Response(IReadOnlyList<Item> Users);

    public record Item(long Id, string Username, string Email, RoleDto Role, AddressDto Address);

    public record RoleDto(int Value, string Name);

    public class Handler(IUserRepository userRepository) : IRequestHandler<Query, Response>
    {
        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            var filter = new UserFilter(request.Id, request.Email, request.Skip, request.Take);
            var users = await userRepository.GetAsync(filter, cancellationToken);
            return new Response(users.Select(Map).ToList());
        }

        private static Item Map(User user) => new(
            user.Id,
            user.Username,
            user.Email,
            new RoleDto((int)user.Role, user.Role.ToString()),
            new AddressDto(user.Address.Country, user.Address.City, user.Address.Street, user.Address.PostalCode));
    }
}
