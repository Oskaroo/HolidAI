using System.Threading;
using System.Threading.Tasks;
using HolidAI.Services.Offers.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Offers.Application.Offers.Commands;

public class RemoveFromFavorites
{
    public record Command(long UserId, long OfferId) : IRequest<Response>;

    public record Response(long OfferId);

    public class Handler(IApplicationDbContext db, IOffersListCacheInvalidator listCache) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            var favorite = await db.UserFavorites
                .FirstOrDefaultAsync(uf => uf.UserId == request.UserId && uf.OfferId == request.OfferId, cancellationToken);

            if (favorite is not null)
            {
                db.UserFavorites.Remove(favorite);
                await db.SaveChangesAsync(cancellationToken);
                await listCache.InvalidateAsync(cancellationToken);
            }

            return new Response(request.OfferId);
        }
    }
}
