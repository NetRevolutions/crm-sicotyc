using Jarasoft.Sicotyc.Application.Abstractions.Persistence;
using Jarasoft.Sicotyc.Domain.Entities;
using Jarasoft.Sicotyc.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Jarasoft.Sicotyc.Infrastructure.Persistence.Repositories
{
    public sealed class CompanyRepository(
        SicotycDbContext context)
        : ICompanyRepository
    {
        public async Task<Company?> GetByIdAsync(
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.Companies
                .FirstOrDefaultAsync(
                    x => x.Id == companyId,
                    cancellationToken);
        }
        public async Task<Company?> GetByRucAsync(
            Ruc ruc,
            CancellationToken cancellationToken = default)
        {
            return await context.Companies
                .FirstOrDefaultAsync(
                    company => company.Ruc == ruc,
                    cancellationToken);
        }

        public async Task AddAsync(
            Company company, 
            CancellationToken cancellationToken = default)
        {
            await context.Companies.AddAsync(
                company, 
                cancellationToken);
        }

        public Task<bool> ExistsByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return context.Companies
                .AnyAsync(
                    x => x.Id == id,
                    cancellationToken);
        }
    }
}
