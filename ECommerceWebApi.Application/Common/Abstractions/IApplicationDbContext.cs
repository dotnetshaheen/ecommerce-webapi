using Microsoft.EntityFrameworkCore;
using ECommerceWebApi.Domain;

namespace ECommerceWebApi.Application.Common.Abstractions;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
