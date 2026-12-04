using Cloudy.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cloudy.Application.Abstract.Persistence;

public interface IDbContext
{
    public DbSet<Resource>  Resources { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}