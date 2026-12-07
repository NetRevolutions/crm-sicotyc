using Jarasoft.Sicotyc.Domain.Models;

namespace Jarasoft.Sicotyc.Domain.ValueObjects
{
    public sealed record Ruc
    {
        public string Value { get; }

        private Ruc(string value)
        {
            Value = value;
        }

        public static Result<Ruc> Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return Result<Ruc>.Failure("El RUC no puede estar vacío.");
            }
            if (value.Length != 11)
            {
                return Result<Ruc>.Failure("El RUC debe tener 11 dígitos.");
            }
            if (value.Any(character => character is < '0' or > '9'))
            {
                return Result<Ruc>.Failure("El RUC debe contener solo dígitos.");
            }
            return Result<Ruc>.Success(new Ruc(value));
        }
    }
}
