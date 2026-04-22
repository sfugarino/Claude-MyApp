namespace MyApp.Domain.ValueObjects;

public readonly record struct Money(decimal Amount, string Currency = "USD")
{
    public Money(decimal amount) : this(amount, "USD") { }

    public static Money operator +(Money left, Money right)
    {
        return new Money(left.Amount + right.Amount, left.Currency);
    }

    public static Money operator -(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new InvalidOperationException("Cannot subtract money of different currencies");

        return new Money(left.Amount - right.Amount, left.Currency);
    }

    public override string ToString() => $"{Amount:C} {Currency}";
}