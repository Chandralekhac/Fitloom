using Fitloom.Api.Models;

namespace Fitloom.Api.Services;

public interface IDesignService
{
    Task<Design> CreateAsync(string description, CancellationToken cancellationToken);

    Task<IReadOnlyList<Design>> GetAllAsync(CancellationToken cancellationToken);

    Task<Design?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
