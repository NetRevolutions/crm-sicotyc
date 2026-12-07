using Jarasoft.Sicotyc.Application.Abstractions.Authentication;
using Jarasoft.Sicotyc.Application.Abstractions.Identity;
using Jarasoft.Sicotyc.Application.Abstractions.Persistence;
using Jarasoft.Sicotyc.Application.Exceptions;
using Jarasoft.Sicotyc.Domain.Entities;
using Jarasoft.Sicotyc.Domain.ValueObjects;

namespace Jarasoft.Sicotyc.Application.Features.Authentication.Commands.Register;

public sealed class RegisterUserHandler(
    ICompanyRepository companyRepository,
    IUbigeoRepository ubigeoRepository,
    IIdentityService identityService,
    IUnitOfWork unitOfWork)
{
    public async Task<RegisterUserResult> HandleAsync(
    RegisterUserCommand command,
    CancellationToken cancellationToken = default)
    {
        var email = command.Email.Trim();
        var ruc = command.Ruc.Trim();
        var idDist = command.IdDist.Trim();
        var rucResult = Ruc.Create(ruc);

        if (!rucResult.IsSuccess || rucResult.Data is null)
        {
            throw new ValidationException(
                string.Join("; ", rucResult.Errors));
        }

        if (await identityService.EmailExistsAsync(
                email,
                cancellationToken))
        {
            throw new ConflictException(
                "Ya existe un usuario registrado con ese correo.");
        }

        await unitOfWork.BeginTransactionAsync(
            cancellationToken);

        try
        {
            var company = await companyRepository.GetByRucAsync(
                rucResult.Data,
                cancellationToken);

            if (company is null)
            {
                var ubigeoExists =
                    await ubigeoRepository.ExistsByIdDistAsync(
                        idDist,
                        cancellationToken);

                if (!ubigeoExists)
                {
                    throw new ValidationException(
                        $"El Ubigeo '{idDist}' no existe.");
                }

                var companyResult = Company.Create(
                    rucResult.Data,
                    command.NombreEmpresa,
                    command.Direccion,
                    email: command.CompanyEmail,
                    idDist: idDist);

                if (!companyResult.IsSuccess || companyResult.Data is null)
                {
                    throw new ValidationException(
                        string.Join("; ", companyResult.Errors));
                }

                company = companyResult.Data;

                await companyRepository.AddAsync(
                    company,
                    cancellationToken);

                await unitOfWork.SaveChangesAsync(
                    cancellationToken);
            }

            var registration =
                await identityService.CreateUserAsync(
                    company.Id,
                    command.FirstName,
                    command.LastName,
                    command.Email,
                    command.Password,
                    ApplicationRoles.User,
                    cancellationToken);

            if (!registration.Succeeded)
            {
                throw new ValidationException(
                    string.Join("; ", registration.Errors));
            }

            await unitOfWork.CommitTransactionAsync(
                cancellationToken);

            return new RegisterUserResult(
                registration.UserId!.Value,
                company.Id,
                email);
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync(
                cancellationToken);

            throw;
        }
    }
}