using System.Threading;
using System.Threading.Tasks;

namespace HolidAI.Services.Offers.Application.Interfaces;

public interface IOffersListCacheInvalidator
{
    Task InvalidateAsync(CancellationToken cancellationToken);
}
