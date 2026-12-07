using Jarasoft.Sicotyc.Domain.Entities;
using Jarasoft.Sicotyc.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Jarasoft.Sicotyc.Application.Abstractions.Persistence
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByRucAsync(
            Ruc ruc,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            Company company,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        // ICompanyRepository
        Task<Company?> GetByIdAsync(
            Guid companyId,
            CancellationToken cancellationToken = default);
    }
}
