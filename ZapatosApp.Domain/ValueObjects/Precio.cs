namespace ZapatosApp.Domain.ValueObjects;

public class Precio
{
    public decimal Valor { get; private set; }
    public string Moneda { get; private set; }

    public Precio(decimal valor, string moneda = "BOB")
    {
        if (valor < 0)
            throw new ArgumentException("El precio no puede ser negativo", nameof(valor));
        
        if (string.IsNullOrWhiteSpace(moneda))
            throw new ArgumentException("La moneda es requerida", nameof(moneda));

        Valor = valor;
        Moneda = moneda;
    }

    public override string ToString()
    {
        return $"{Valor:C} {Moneda}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Precio other)
            return false;

        return Valor == other.Valor && Moneda == other.Moneda;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Valor, Moneda);
    }
}