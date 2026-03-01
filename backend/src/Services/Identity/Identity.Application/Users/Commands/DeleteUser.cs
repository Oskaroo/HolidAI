using HolidAI.Services.Identity.Application.Ports;
using MediatR;

namespace HolidAI.Services.Identity.Application.Users.Commands;

public class DeleteUser
{
    public record Command(long Id) : IRequest<Response>;
    public record Response(long Id);

    public class Handler(IUserRepository userRepository) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            await userRepository.DeleteAsync(request.Id, cancellationToken);
            
            return new Response(request.Id);
        }
    }
}


//To check will be FluentValidator
