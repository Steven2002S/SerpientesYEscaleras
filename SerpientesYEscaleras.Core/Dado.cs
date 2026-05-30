namespace SerpientesYEscaleras.Core;

public interface IDado
{
    int Lanzar();
}

public class Dado : IDado
{
    private const int ValorMinimo = 1;
    private const int ValorMaximo = 6;
    private readonly Random _random = new();

    public int Lanzar()
    {
        return _random.Next(ValorMinimo, ValorMaximo + 1);
    }
}
