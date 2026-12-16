using Nous.Domain.Common;

namespace Nous.Domain.Catalog;

/// <summary>Valor en pesos colombianos (COP), entero y sin decimales.</summary>
public sealed record Money
{
    public decimal Amount { get; }

    public Money(decimal amount)
    {
        if (amount < 0)
            throw new DomainException("money_negative", "El valor no puede ser negativo");
        if (amount != decimal.Truncate(amount))
            throw new DomainException("money_with_decimals", "El valor en pesos no lleva decimales");

        Amount = amount;
    }
}
