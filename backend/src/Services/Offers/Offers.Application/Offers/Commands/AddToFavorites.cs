using System.Threading;
using System.Threading.Tasks;
using HolidAI.BuildingBlocks.Common.Exceptions;
using HolidAI.Services.Offers.Application.Interfaces;
using HolidAI.Services.Offers.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HolidAI.Services.Offers.Application.Offers.Commands;

public class AddToFavorites
{
    public record Command(long UserId, long OfferId) : IRequest<Response>;

    public record Response(long OfferId);

    public class Handler(IApplicationDbContext db, IOffersListCacheInvalidator listCache) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            var offer = await db.Offers.FirstOrDefaultAsync(o => o.Id == request.OfferId, cancellationToken);
            if (offer is null)
                throw new NotFoundException("Offer", request.OfferId);

            var exists = await db.UserFavorites
                .AnyAsync(uf => uf.UserId == request.UserId && uf.OfferId == request.OfferId, cancellationToken);
            if (exists)
                return new Response(request.OfferId);

            db.UserFavorites.Add(new UserFavorite
            {
                UserId = request.UserId,
                OfferId = request.OfferId
            });
            await db.SaveChangesAsync(cancellationToken);
            await listCache.InvalidateAsync(cancellationToken);
            return new Response(request.OfferId);
        }
    }
}
