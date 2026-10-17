using Fitloom.Api.Data;
using Fitloom.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitloom.Api.Services;

public sealed class DesignService(FitloomDbContext dbContext) : IDesignService
{
    public async Task<Design> CreateAsync(
        string description,
        CancellationToken cancellationToken)
    {
        var design = new Design
        {
            Description = description.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        dbContext.Designs.Add(design);
        await dbContext.SaveChangesAsync(cancellationToken);
        return design;
    }

    public async Task<IReadOnlyList<Design>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Designs
            .OrderByDescending(design => design.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<Design?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Designs.SingleOrDefaultAsync(
            design => design.Id == id,
            cancellationToken);
}
