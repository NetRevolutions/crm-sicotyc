using Jarasoft.Sicotyc.Domain.Models;
using Jarasoft.Sicotyc.Domain.ValueObjects;

namespace Jarasoft.Sicotyc.Domain.Entities;

public sealed class Company : BaseEntity
{
    public Ruc Ruc { get; }
    public string NombreEmpresa { get; private set; }
    public string Direccion { get; }
    public string? NombreComercial { get; private set; }
    public string? EstadoContribuyente { get; private set; }
    public string? CondicionContribuyente { get; private set; }
    public bool ActualizadoDeSunat { get; private set; }
    public DateTime? FechaActualizacionSunat { get; private set; }
    public string? Email { get; private set; }
    public string IdDist { get; private set; } = null!;
    public Ubigeo? Ubigeo { get; private set; }

    private Company()
    {
    }

    public Company(
        Ruc ruc,
        string nombreEmpresa,
        string direccion,
        string? nombreComercial,
        string? estadoContribuyente,
        string? condicionContribuyente,
        bool actualizadoDeSunat,
        DateTime? fechaActualizacionSunat,
        string? email,
        Ubigeo? ubigeo,
        string? idDist = null)
    {
        Ruc = ruc;
        IdDist = ubigeo?.IdDist ?? idDist
            ?? throw new ArgumentException(
                "El código de Ubigeo es obligatorio.",
                nameof(idDist));
        NombreEmpresa = nombreEmpresa;
        Direccion = direccion;
        NombreComercial = nombreComercial;
        EstadoContribuyente = estadoContribuyente;
        CondicionContribuyente = condicionContribuyente;
        ActualizadoDeSunat = actualizadoDeSunat;
        FechaActualizacionSunat = fechaActualizacionSunat;
        Email = email;
        Ubigeo = ubigeo;
    }

    public Company(
        string ruc,
        string nombreEmpresa,
        string direccion,
        string idDist,
        string? email = null)
        : this(
            CreateRucOrThrow(ruc),
            nombreEmpresa,
            direccion,
            null,
            null,
            null,
            false,
            null,
            email,
            null,
            idDist.Trim())
    {
    }

    private static Ruc CreateRucOrThrow(string value)
    {
        var result = Ruc.Create(value.Trim());

        if (!result.IsSuccess || result.Data is null)
        {
            throw new ArgumentException(
                string.Join("; ", result.Errors),
                nameof(value));
        }

        return result.Data;
    }

    public static Result<Company> Create(
        Ruc ruc,
        string nombreEmpresa,
        string direccion,
        string? nombreComercial = null,
        string? estadoContribuyente = null,
        string? condicionContribuyente = null,
        bool actualizadoDeSunat = false,
        DateTime? fechaActualizacionSunat = null,
        string? email = null,
        Ubigeo? ubigeo = null,
        string? idDist = null)
    {
        var result = new List<string>();
        idDist = ubigeo?.IdDist ?? idDist;

        if (string.IsNullOrWhiteSpace(nombreEmpresa))
        {
            result.Add("El nombre de la empresa no puede estar vacío.");
        }
        if (string.IsNullOrWhiteSpace(direccion))
        {
            result.Add("La dirección no puede estar vacía.");
        }
        if (string.IsNullOrWhiteSpace(email) == false && !email.Contains("@"))
        {
            result.Add("El correo electrónico no es válido.");
        }
        if (string.IsNullOrWhiteSpace(idDist))
        {
            result.Add("El código de ubigeo es obligatorio.");
        }
        else if (idDist.Length != 6)
        {
            result.Add("El código de ubigeo debe tener 6 dígitos.");
        }

        if (result.Any())
        {
            return Result<Company>.Failure(result);
        }

        return Result<Company>.Success(new Company(
            ruc,
            nombreEmpresa.Trim(),
            direccion.Trim(),
            nombreComercial?.Trim(),
            estadoContribuyente?.Trim(),
            condicionContribuyente?.Trim(),
            actualizadoDeSunat,
            fechaActualizacionSunat,
            email?.Trim(),
            ubigeo,
            idDist)
        );
    }

    public Result ActualizarDatosDeSunat(
        Ruc ruc,
        string nombreEmpresa,
        string? nombreComercial,
        string? estadoContribuyente,
        string? condicionContribuyente,
        DateTime updatedAtUtc)
    {
        var result = new List<string>();

        if (!string.IsNullOrEmpty(ruc.Value) && ruc.Value != Ruc.Value)
        {
            result.Add("El RUC no puede ser modificado.");
        }
        if (string.IsNullOrWhiteSpace(nombreEmpresa))
        {
            result.Add("El nombre de la empresa no puede estar vacío.");
        }
        if (!string.IsNullOrWhiteSpace(nombreComercial) && nombreComercial.Length > 100)
        {
            result.Add("El nombre comercial no puede tener más de 100 caracteres.");
        }
        if (!string.IsNullOrWhiteSpace(estadoContribuyente) && estadoContribuyente.Length > 50)
        {
            result.Add("El estado del contribuyente no puede tener más de 50 caracteres.");
        }
        if (!string.IsNullOrWhiteSpace(condicionContribuyente) && condicionContribuyente.Length > 50)
        {
            result.Add("La condición del contribuyente no puede tener más de 50 caracteres.");
        }

        if (result.Any())
        {
            return Result.Failure(result);
        }
        NombreComercial = nombreComercial?.Trim();
        EstadoContribuyente = estadoContribuyente?.Trim();
        CondicionContribuyente = condicionContribuyente?.Trim();
        NombreEmpresa = nombreEmpresa.Trim();
        ActualizadoDeSunat = true;
        FechaActualizacionSunat = updatedAtUtc;
        return Result.Success();
    }
}