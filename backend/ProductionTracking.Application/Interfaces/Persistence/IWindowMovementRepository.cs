using ProductionTracking.Domain.Entities;

namespace ProductionTracking.Application.Interfaces.Persistence;

public interface IWindowMovementRepository
{
    Task<IReadOnlyList<WindowMovement>> GetByPublicIdAsync(Guid publicId, CancellationToken cancellationToken = default);
}
